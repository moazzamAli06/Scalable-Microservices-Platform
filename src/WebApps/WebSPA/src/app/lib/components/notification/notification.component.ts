import { ScrollingModule } from '@angular/cdk/scrolling';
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
  imports: [CommonModule, RouterModule, TranslateModule, ScrollingModule],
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
  isLoadingMore = false;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  hasMoreData = true;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userService = inject(UserService);
  _userInfo: UserProfile | null = storage.getUserInfo();
  notifications$ = new BehaviorSubject<Notification[]>([]);

  unreadCount$ = this.notifications$.pipe(
    map(notifications => (notifications || []).filter(n => !n.isRead).length),
  );

  ngOnInit(): void {
    this._signalrService.onNotificationEvent('ReceiveNotification', (notification: Notification) => {
      const newNotification: Notification = {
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
      };
      // Add new notification to the beginning of the list
      const currentNotifications = this.notifications$.getValue();
      this.notifications$.next([newNotification, ...currentNotifications]);
      // Update total items count since we received a new notification
      this.totalItems++;
      // Play sound when notification arrives
      this.playSound();
    });

    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });
    this.currentPage = 1;
    this.getNotifications();
  }

  getNotifications(isLoadMore: boolean = false): void {
    if (!this.hasMoreData && isLoadMore) return;

    const payload: NotificationPayload = {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
    };

    if (isLoadMore) {
      this.isLoadingMore = true;
    } else {
      this.isLoading = true;
    }

    this._notificationService.getNotifications(payload).subscribe({
      next: response => {
        if (response.success) {
          const currentNotifications = this.notifications$.getValue();
          let updatedNotifications: Notification[];
          
          if (isLoadMore) {
            // Append new notifications for pagination
            updatedNotifications = [...currentNotifications, ...response.data.data];
          } else {
            // Initial load - replace with new data
            updatedNotifications = response.data.data;
          }
          
          this.notifications$.next(updatedNotifications);
          this.totalItems = response.data.totalRecords;
          this.currentPage = response.data.pageNumber;
          this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          // Check if we have more data to load
          this.hasMoreData = updatedNotifications.length < response.data.totalRecords;
          
          this.isLoading = false;
          this.isLoadingMore = false;
        }
      },
      error: err => {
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

  onScroll(): void {
    const viewport = document.querySelector('.notification-viewport') as HTMLElement;
    if (!viewport) return;

    const scrollThreshold = 85; // Trigger when 85px from bottom
    const scrollTop = viewport.scrollTop;
    const scrollHeight = viewport.scrollHeight;
    const clientHeight = viewport.clientHeight;

    // Trigger only when scrolling down and near the bottom
    if (
      scrollHeight - scrollTop <= clientHeight + scrollThreshold &&
      !this.isLoading &&
      !this.isLoadingMore &&
      this.hasMoreData
    ) {
      this.currentPage++;
      this.getNotifications(true);
    }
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

  private playSound(): void {
    const audio = new Audio('assets/notification/notification.mp3');
    audio.play().catch(err => console.error('Error playing sound:', err));
  }
}