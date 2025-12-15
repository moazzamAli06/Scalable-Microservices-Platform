import { ChangeDetectorRef, Component, OnInit, ViewChild } from '@angular/core';
import { MessagingService, SignalrService } from '@lib/services';
import { ConnectedUser, NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { storage, common } from '@lib/utils';
import { filter, Subject, takeUntil } from 'rxjs';
import { UserRole } from '@lib/enums/user-role.enum';
import { NavigationStart, Router } from '@angular/router';
import { NavigationService } from '@lib/services/navigation/navigation.service';
import { ChatboxComponent } from '../shared/chatbox/chatbox.component';
import { ChatService } from '@lib/services';

@Component({
  selector: 'app-chatboxtab',
  standalone: true,
  imports: [CommonModule, ChatboxComponent],
  templateUrl: './chatboxtab.component.html',
  styleUrl: './chatboxtab.component.css',
})
export class ChatboxtabComponent implements OnInit {
  isCollapsed = true;
  userRoles = UserRole;
  userRole = storage.getUserRole();
  commonUtils = common;
  newMessageRecieved = false;
  activeUser: ConnectedUser | NetworkItem | null = null;
  cameFromDashboard = false;
  @ViewChild(ChatboxComponent) chatboxComponent!: ChatboxComponent;
  private destroy$ = new Subject<void>();
  private userOnlineHandler = (userId: string) => {
    if (userId === this.activeUser?.id) {
      this.activeUser!.status = 0;
      this.cdr.detectChanges();
    }
  };
  private userOfflineHandler = (userId: string) => {
    if (userId === this.activeUser?.id) {
      this.activeUser!.status = 2;
      this.cdr.detectChanges();
    }
  };
  constructor(
    private chatService: ChatService,
    private messagingService: MessagingService,
    private navigationService: NavigationService,
    private _signalrService: SignalrService,
    private cdr: ChangeDetectorRef,
    private router: Router,
  ) {}

  ngOnInit(): void {
    this.checkUserStatus();
    this.getActiveUser();
    const prevRoute = this.navigationService.previousUrl;
    if ((prevRoute && prevRoute.includes('/')) || prevRoute === null) {
      this.cameFromDashboard = true;
    }
    this.router.events.pipe(filter(event => event instanceof NavigationStart)).subscribe(() => {
      this.isCollapsed = true;
    });

    this.chatService.newMessageReceived$.pipe(filter(userId => userId === this.activeUser?.id)).subscribe(userId => {
      this.newMessageRecieved = true;
    });
  }

  getActiveUser(): void {
    this.messagingService
      .getActiveUser()
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.activeUser = user;
        if (user) {
          this.chatService.initializeChat(user.id);
          this.isCollapsed = this.cameFromDashboard && this.userRole === this.userRoles.Advisor ? true : false;
          this.cameFromDashboard = false;
        } else {
          this.chatService.reset(this.activeUser?.id || '');
        }
      });
  }

  checkUserStatus(): void {
    this._signalrService.onNetworkEvent('UserIsOnline', this.userOnlineHandler);
    this._signalrService.onNetworkEvent('UserIsOffline', this.userOfflineHandler);
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && this.activeUser) {
      this.chatService.loadPreviousMessages(this.activeUser.id);
    }
  }

  onSendMessage(message: string): void {
    if (this.activeUser) {
      this.chatService.sendMessage(this.activeUser.id, message);
    }
  }

  toggleCollapse(): void {
    this.isCollapsed = !this.isCollapsed;
    this.newMessageRecieved = false;
    setTimeout(() => this.chatboxComponent.scrollToBottom(), 0);
  }

  closeChat(): void {
    if (this.activeUser) {
      this.chatService.clearChatState(this.activeUser.id);
    }
    this.messagingService.setChatWindowState();
    this.activeUser = null;
    this.isCollapsed = true;
  }

  ngOnDestroy(): void {
    if (this.activeUser) {
      this.chatService.clearChatState(this.activeUser.id);
    }
    this._signalrService.offNetworkEvent('UserIsOnline', this.userOnlineHandler);
    this._signalrService.offNetworkEvent('UserIsOffline', this.userOfflineHandler);
    this.destroy$.next();
    this.destroy$.complete();
    this.chatService.destroy();
  }
}
