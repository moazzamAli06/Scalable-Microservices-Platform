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

@Component({
  selector: 'app-notification',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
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
  activeTab: 'notification' | 'broadcast' = 'notification';
  isLoading = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userService = inject(UserService);
  _userInfo: UserProfile | null = storage.getUserInfo();
  notifications: Notification[] = [];
  notifications$ = new BehaviorSubject<Notification[]>([]);

  // Dummy broadcast data
  broadcastNotifications: Notification[] = [
    {
      id: 'broadcast-1',
      senderId: 'promentum',
      receiverId: 'all',
      title: 'Big investment, big opportunities',
      details: 'A cash bank deposit is the simplest, most easily understandable investment asset...',
      createdOn: new Date(Date.now() - 12 * 60 * 1000), // 12 minutes ago
      isRead: false,
      senderName: 'Promentum',
      senderProfileImageUrl: '',
      type: 3,
      createdBy: 'system',
      modifiedBy: '',
      modifiedOn: new Date(0) ,
      isDeleted: false,
    },
    {
      id: 'broadcast-2',
      senderId: 'dinero',
      receiverId: 'all',
      title: 'Dinero affolder et webinar',
      details: 'Er du klar til at tage kontrol over din ekonomiske fremtid? Deltag i et indsigtsfulat webinar...',
      createdOn: new Date(Date.now() - 2 * 24 * 60 * 60 * 1000), // 2 days ago
      isRead: false,
      senderName: 'Dinero',
      senderProfileImageUrl: '',
      type: 3,
      createdBy: 'system',
      modifiedBy: '',
      modifiedOn: new Date(0) ,
      isDeleted: false,
    },
  ];

  // Combined unread count for both notifications and broadcasts
  unreadCount$ = this.notifications$.pipe(
    map(notifications => {
      const regularUnread = (notifications || []).filter(n => !n.isRead).length;
      const broadcastUnread = this.broadcastNotifications.filter(n => !n.isRead).length;
      return regularUnread + broadcastUnread;
    }),
  );

  ngOnInit(): void {
    this._signalrService.onNotificationEvent('ReceiveNotification', (notification: Notification) => {
      this.notifications.unshift({
        id: notification.id,
        senderId: notification.senderId,
        receiverId: notification.receiverId,
        title: notification.title,
        details: notification.details,
        createdOn: notification.createdOn,
        isRead: notification.isRead,
        senderName: notification.senderName,
        senderProfileImageUrl: notification.senderProfileImageUrl,
        type: notification.type,
        createdBy: notification.createdBy,
        modifiedBy: notification.modifiedBy,
        modifiedOn: notification.modifiedOn,
        isDeleted: notification.isDeleted,
      });
      const updatedNotification = [...this.notifications, ...this.notifications$.getValue()];
      this.notifications$.next(updatedNotification);
    });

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
        }
      },
      error: err => {
        this.notifications$.next(this.notifications);
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  get filteredNotifications() {
    if (this.activeTab === 'notification') {
      return this.notifications$.getValue();
    }
    return this.broadcastNotifications; // Return broadcast data when tab is active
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

  setTab(tab: 'notification' | 'broadcast'): void {
    this.activeTab = tab;
  }

  markAsRead(notification: Notification): void {
    notification.isRead = true;
    if (this.activeTab === 'notification') {
      this.notifications$.next([...this.notifications$.getValue()]);
    } else {
      this.broadcastNotifications = [...this.broadcastNotifications];
    }
  }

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
