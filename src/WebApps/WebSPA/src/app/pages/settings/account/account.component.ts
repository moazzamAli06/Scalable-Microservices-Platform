import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { UserProfile, Interest, UserProfileData, InvitePayload, AssociatedUser } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { Observable, Subject, takeUntil } from 'rxjs';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { countries } from '@lib/constants';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { TranslateModule } from '@ngx-translate/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { AssociatedUserTypePipe } from '@lib/pipes/associated-user-type.pipe';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    CardComponent,
    RouterModule,
    UserCardComponent,
    SkeletonLoaderComponent,
    ButtonComponent,
    TranslateModule,
    AssociatedUserTypePipe,
  ],
  templateUrl: './account.component.html',
})
export class AccountComponent implements OnInit, OnDestroy {
  isProfileLoaded = false;
  sensitiveProfileFields = SensitiveProfileFields;
  editBusinessProfileUrl = '/settings/add-business/';
  editHoldingProfileUrl = '/settings/add-holding/';
  data$!: Observable<UserProfile & { userInterests: string[]; availableInterests: Interest[] }>;
  selectedInterestIds: string[] = []; // Tracks selected interest IDs
  userProfileData: UserProfileData | null = null;
  private destroy$ = new Subject<void>();
  isPublicProfile = false;
  btnLoadingState = false;
  commonUtils = common;
  constructor(
    private _userService: UserService,
    private _notificationService: ErrorHandlerService,
    private route: ActivatedRoute,
    private _networkService: NetworkService,
    private _messagingService: MessagingService,
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const userId = params.get('id');
      if (userId) {
        this.isPublicProfile = true;
        this.isProfileLoaded = false;
        this.userProfileData = null;
        this.userPublicProfile(userId);
      } else {
        this.accountDetails(storage.getUserId());
      }
    });
  }

  goBack(): void {
    window.history.back();
  }

  userPublicProfile(userId: string): void {
    this._userService
      .getUserPublicProfile(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.userProfileData = response.data;
            this.isProfileLoaded = true;
          }
        },
        error: err => {
          console.error('Error fetching user profile:', err);
        },
      });
  }

  accountDetails(userId: string): void {
    this._userService
      .getUserProfile(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.userProfileData = response.data;
            // Map owner to each company
            if (response.data.businessCompanies) {
              response.data.businessCompanies.forEach((company: any) => {
                company.owner = company.associatedUsers?.find(
                  (user: AssociatedUser) => user.userId === company.ownerId
                );
                // Remove owner from associatedUsers if found
                if (company.owner) {
                  company.associatedUsers = company.associatedUsers?.filter(
                    (user: AssociatedUser) => user.userId !== company.ownerId
                  );
                }
              });
            }
            if (response.data?.businessCompanies)
              if (response.data?.holdingCompany)
                //this.editBusinessProfileUrl = '/settings/edit-business/'.concat(response.data?.businessCompany?.id);
                this.editHoldingProfileUrl = '/settings/edit-holding/'.concat(response.data?.holdingCompany?.id);
            this.getSelectedInterests();
            this.isProfileLoaded = true;
          }
        },
        error: err => {
          console.error('Error fetching user profile:', err);
        },
      });
  }

  getSelectedInterests(): void {
    this.selectedInterestIds = this.userProfileData
      ? this.userProfileData.userInterests.map(userInterest => userInterest.interestId)
      : [];
  }

  onSelectedInterests(interestsIds: string[]): void {
    this._userService
      .saveUserInterests(storage.getUserId(), interestsIds)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  getCountryName(countryCode: string): string {
    const country = countries.find(c => c.code === countryCode);
    return country ? country.name : '';
  }

  onSelectedOption(event: { option: number; for: number }): void {
    this._userService
      .updateProfileFieldVisibility(storage.getUserId(), event.for, event.option)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  sendInvite(userId: string): void {
    this.btnLoadingState = true;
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
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
            if (this.userProfileData) {
              this.userProfileData.userInfo.status = 2;
            }
            this.btnLoadingState = false;
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  accept(userId: string): void {
    this.btnLoadingState = true;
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
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
            // this.getNetworks();
            // this.searchSubject.next('');
            this.btnLoadingState = false;
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  reject(userId: string): void {
    this.btnLoadingState = true;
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
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
            if (this.userProfileData) {
              this.userProfileData.userInfo.status = 0;
            }
            this.btnLoadingState = false;
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  isCurrentUserCompanyOwner(companyId: string): boolean {
    const currentUserId = storage.getUserId();
    if (!this.userProfileData) {
      return false;
    }

    // Check businessCompanies
    const businessCompany = (this.userProfileData.businessCompanies || []).find(
      company => company.id === companyId
    );
    if (businessCompany) {
      return businessCompany.ownerId === currentUserId;
    }
    return false;
  }

  openChat(user: any): void {
    this._messagingService.setActiveUser(user);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
