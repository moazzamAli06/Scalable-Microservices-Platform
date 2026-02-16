import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { UserRole } from '@lib/enums/user-role.enum';
import { ConnectedUser, InvitePayload, NetworkItem } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { EntrepreneurComponent } from '@pages/advisor/entrepreneur/entrepreneur.component';
import { NewAssignedUserComponent } from '@pages/advisor/new-assigned-user/new-assigned-user.component';
import { CommunicationCenterComponent } from '@pages/dashboard/advisor/communication-center/communication-center.component';
import { Subject, takeUntil } from 'rxjs';
import { AdvisorComponent } from '../advisor/advisor.component';
import { CommunityComponent } from '../community/community.component';
import { ResourcesComponent } from '../resources/resources.component';
import { UserProfileComponent } from '../user-profile/user-profile.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    ResourcesComponent,
    CommunityComponent,
    UserProfileComponent,
    AdvisorComponent,
    CommunicationCenterComponent,
    NewAssignedUserComponent,
    EntrepreneurComponent,
    ButtonComponent,
    TranslateModule,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent implements OnInit, OnDestroy {
  userRole = storage.getUserRole();
  userRoles = UserRole;
  userProfiles: NetworkItem[] = [];
  btnLoadingState: Record<string, boolean> = {}; // Track loading by user ID
  destroy$ = new Subject<void>();
  showEntrepreneurProfilePrompt = false;
  constructor(
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _messagingService: MessagingService,
    private translate: TranslateService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.checkProfilePromptForNewUsers();
    this.getUnconnectedUsers();
  }

  getUnconnectedUsers(): void {
    this._networkService
      .getUnconnectedUserNetwork({
        userId: storage.getUserId(),
        pageNumber: 1,
        pageSize: 2,
        query: '',
      })
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this.userProfiles = response.data as unknown as NetworkItem[];
        }
      });
  }

  private checkProfilePromptForNewUsers(): void {
    const userId = storage.getUserId();
    const key = `entrepreneurFreeProfilePromptShown_${userId}`; // per-user flag: 'pending' | 'done' | null
    const flag = localStorage.getItem(key);
    const role = storage.getUserRole();

    const isPromentum = role === UserRole.Promentum;
    const isAdvisor = role === UserRole.Advisor;
    const isAdmin = role === 'Admin';

    if (!isPromentum && !isAdvisor && !isAdmin) {
      if (flag === 'pending') {
        this.showEntrepreneurProfilePrompt = true;
      } else if (flag === null) {
        // first time we detect an eligible role for this user
        localStorage.setItem(key, 'pending');
        this.showEntrepreneurProfilePrompt = true;
      }
    }
  }

  onGoToProfilePrompt(): void {
    const userId = storage.getUserId();
    localStorage.setItem(`entrepreneurFreeProfilePromptShown_${userId}`, 'done');
    this.showEntrepreneurProfilePrompt = false;
    this.router.navigate(['/settings/account']);
  }

  onSkipProfilePrompt(): void {
    const userId = storage.getUserId();
    localStorage.setItem(`entrepreneurFreeProfilePromptShown_${userId}`, 'done');
    this.showEntrepreneurProfilePrompt = false;
  }

  sendInvite(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: storage.getUserId(),
      receiverId: userId,
      isAccepted: false,
    };
    this._networkService
      .sendInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response) {
            /* this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
            this.userProfiles.map(u => {
              if (userId === u.id) {
                u.status = 2;
              }
            }); */
            this.getUnconnectedUsers();
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  accept(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: true,
    };
    this._networkService
      .acceptInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.acceptSuccess') });
            this.getUnconnectedUsers();
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  reject(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: false,
    };
    this._networkService
      .rejectInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.rejectSuccess') });
            this.userProfiles.map(u => {
              if (userId === u.id) {
                u.status = 0;
              }
            });
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  openChat(user: ConnectedUser): void {
    this._messagingService.setActiveUser(user);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
