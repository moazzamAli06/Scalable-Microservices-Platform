import { CommonModule } from '@angular/common';
import { Component, ElementRef, HostListener, OnInit, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { InvitePayload, Notification, NotificationPayload, UserProfile } from '@lib/interfaces';
import { ErrorHandlerService, NetworkService, NotificationService, SignalrService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import moment from 'moment';
import { BehaviorSubject } from 'rxjs';
import { map } from 'rxjs/operators';
import { ButtonComponent } from '../shared/button/button.component';

@Component({
  selector: 'app-notification',
  standalone: true,
  imports: [CommonModule, ButtonComponent, RouterModule, TranslateModule],
  templateUrl: './notification.component.html',
  styleUrls: ['./notification.component.css'],
})
export class NotificationComponent implements OnInit {
  constructor(
    private _notificationService: NotificationService,
    private _signalrService: SignalrService,
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private eRef: ElementRef,
  ) {}
  commonUtils = common;
  isNotificationTabOpen: boolean = false;
  activeTab: 'all' | 'unread' = 'unread';
  isLoading = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userService = inject(UserService);
  _userInfo: UserProfile | null = storage.getUserInfo();
  notifications: Notification[] = [];
  notifications$ = new BehaviorSubject<Notification[]>([]);
  unreadCount$ =
    this.notifications$.pipe(map(notifications => (notifications || []).filter(n => !n.isRead).length || 0)) || 0;

  ngOnInit(): void {
    this._signalrService.onNotificationEvent('ReceiveNotification', (notificaiton: Notification) => {
      this.notifications.unshift({
        id: notificaiton.id,
        senderId: notificaiton.senderId,
        receiverId: notificaiton.receiverId,
        title: notificaiton.title,
        details: notificaiton.details,
        createdOn: notificaiton.createdOn,
        isRead: notificaiton.isRead,
        senderName: notificaiton.senderName,
        senderProfileImageUrl: notificaiton.senderProfileImageUrl,
        type: notificaiton.type,
        createdBy: notificaiton.createdBy,
        modifiedBy: notificaiton.modifiedBy,
        modifiedOn: notificaiton.modifiedOn,
        isDeleted: notificaiton.isDeleted,
      });
      const updatedNotification = [...this.notifications, ...this.notifications$.getValue()];
      this.notifications$.next(updatedNotification);
    });
    // Subscribe to user data
    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });
    this.currentPage = 1;

    this.getNotifications();
  }

  getNotifications(): void {
    const payload: NotificationPayload = {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
    };
    this._notificationService.getNotifications(payload).subscribe({
      next: response => {
        if (response.success) {
          const updatedNotification = [...response.data.data, ...this.notifications$.getValue()];
          this.notifications$.next(updatedNotification);
          this.totalItems = response.data.totalRecords;
          this.currentPage = response.data.pageNumber;
          this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          this.isLoading = false;
          console.log({ updatedNotification });
        }
      },
      error: err => {
        this.notifications$.next(this.notifications);
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
  get filteredNotifications() {
    if (this.activeTab === 'all') {
      return this.notifications$.getValue();
    }
    return this.notifications$.getValue().filter(n => !n.isRead);
  }

  toggleNotificationTab(): void {
    this.isNotificationTabOpen = !this.isNotificationTabOpen;
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event): void {
    if (this.isNotificationTabOpen && !this.eRef.nativeElement.contains(event.target)) {
      this.isNotificationTabOpen = false;
    }
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscapePress(event: KeyboardEvent): void {
    this.isNotificationTabOpen = false;
  }

  setTab(tab: 'all' | 'unread'): void {
    this.activeTab = tab;
  }

  /* viewProfile(notification: any): void {
    notification.unread = false; // Mark as read
    this.notifications$.next(this.notifications);
  } */

  accept(notification: Notification): void {
    const payload: InvitePayload = {
      senderId: notification.senderId,
      receiverId: notification.receiverId,
      isAccepted: true,
    };
    this.notifications$.next(this.notifications$.getValue().filter(n => n !== notification));
    this._networkService.acceptInvite(payload).subscribe({
      next: response => {
        if (response.success) {
          this.isLoading = false;
        }
      },
      error: err => {
        this.notifications$.next(this.notifications);
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  reject(notification: Notification): void {
    const payload: InvitePayload = {
      senderId: notification.senderId,
      receiverId: notification.receiverId,
      isAccepted: false,
    };
    this.notifications$.next(this.notifications$.getValue().filter(n => n !== notification));
    this._networkService.rejectInvite(payload).subscribe({
      next: response => {
        if (response.success) {
          this._notificationService.removeNotification(notification.id).subscribe({
            next: response => {
              if (response.success) {
                this.isLoading = false;
              }
            },
          });
          this.isLoading = false;
        }
      },
      error: err => {
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  loadMore(): void {
    this.isLoading = true;
    this.currentPage += 1;
    this.getNotifications();
  }

  getFormattedTime(date: string | Date): string {
    const now = moment();
    const inputDate = moment(date);

    const diffInSeconds = now.diff(inputDate, 'seconds');
    const diffInMinutes = now.diff(inputDate, 'minutes');
    const diffInHours = now.diff(inputDate, 'hours');
    const diffInDays = now.diff(inputDate, 'days');
    const diffInMonths = now.diff(inputDate, 'months');
    const diffInYears = now.diff(inputDate, 'years');

    if (diffInSeconds < 60) {
      return 'just now';
    } else if (diffInMinutes < 60) {
      return `${diffInMinutes}m`;
    } else if (diffInHours < 24) {
      return `${diffInHours}h`;
    } else if (diffInDays < 30) {
      return `${diffInDays}d`;
    } else if (diffInMonths < 12) {
      return `${diffInMonths}mo`;
    } else {
      return `${diffInYears}y`;
    }
  }
}
