import { CommonModule } from '@angular/common';
import { Component, ElementRef, HostListener, OnInit, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { InvitePayload, Notification, NotificationPayload, NotificationType, UserProfile } from '@lib/interfaces';
import { ErrorHandlerService, NetworkService, NotificationService, SignalrService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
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
  NotificationType = NotificationType;
  
  constructor(
    private _notificationService: NotificationService,
    private _signalrService: SignalrService,
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _router: Router,
    private eRef: ElementRef,
    private translate: TranslateService,
  ) {}

  commonUtils = common;
  isNotificationTabOpen: boolean = false;
  isLoading = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userService = inject(UserService);
  _userInfo: UserProfile | null = storage.getUserInfo();
  notifications: Notification[] = [];
  notifications$ = new BehaviorSubject<Notification[]>([]);

  unreadCount$ = this.notifications$.pipe(
    map(notifications => (notifications || []).filter(n => !n.isRead).length),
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
        relatedEntityId: notification.relatedEntityId,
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
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
      },
    });
  }

  get filteredNotifications() {
    return this.notifications$.getValue();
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

  markAsRead(notification: Notification): void {
    notification.isRead = true;
    this.notifications$.next([...this.notifications$.getValue()]);
    
    // Handle navigation based on notification type
    if (notification.type === NotificationType.CompanyJoinRequested && notification.relatedEntityId) {
      this.isNotificationTabOpen = false; // Close notification tab before navigating
      this._router.navigate(['/settings/account/manage', notification.relatedEntityId]);
    }else if (notification.type === NotificationType.CompanyClaimAccepted) {
      this.isNotificationTabOpen = false; // Close notification tab before navigating
      this._router.navigate(['/settings/account']);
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
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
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
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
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