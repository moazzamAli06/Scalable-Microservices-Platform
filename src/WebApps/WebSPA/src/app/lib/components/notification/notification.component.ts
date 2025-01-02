import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { storage } from '@lib/utils';
import { BehaviorSubject } from 'rxjs';
import { map } from 'rxjs/operators';
import { NotificationService, ErrorHandlerService, UserService, NetworkService, SignalrService } from '@lib/services';
import { NotificationPayload, NotificationResponse, Notification, UserProfile, InvitePayload } from '@lib/interfaces';


@Component({
  selector: 'app-notification',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notification.component.html',
  styleUrls: ['./notification.component.css'],
})
export class NotificationComponent implements OnInit {
  constructor(private _notificationService: NotificationService, 
    private _signalrService: SignalrService,
    private _networkService : NetworkService,
    private _errorHandler: ErrorHandlerService) {}

  isNotificationTabOpen = false;
  activeTab: 'all' | 'unread' = 'all';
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
    map(notifications => notifications.filter(n => !n.isRead).length)
  );

  ngOnInit() {
    this._signalrService.onNotificationEvent('ReceiveNotification', (notificaiton:Notification) => {
      this.notifications.push({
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
        isDeleted: notificaiton.isDeleted
      });
      this.notifications$.next(this.notifications);
    });
    // Subscribe to user data
    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });

    const payload: NotificationPayload = {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage
    };
    this._notificationService
      .getNotifications(payload)
      .subscribe({
        next: response => {
          if (response.success) {
            this.notifications = response.data.data;
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.isLoading = false;
            this.notifications$.next(this.notifications);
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
    if (this.activeTab === 'all') {
      return this.notifications;
    }
    return this.notifications.filter(n => !n.isRead);
  }

  toggleNotificationTab() {
    this.isNotificationTabOpen = !this.isNotificationTabOpen;
  }

  setTab(tab: 'all' | 'unread') {
    this.activeTab = tab;
  }

  viewProfile(notification: any) {
    alert(`Viewing profile: ${notification.message}`);
    notification.unread = false; // Mark as read
    this.notifications$.next(this.notifications);
  }

  accept(notification: Notification) {
    const payload: InvitePayload = {
      senderId: notification.senderId,
      receiverId: notification.receiverId,
      isAccepted: true
    };
    this._networkService
      .acceptInvite(payload)
      .subscribe({
        next: response => {
          if (response.success) {
            this.notifications.filter(n => n !== notification);
            this.isLoading = false;
            this.notifications$.next(this.notifications.filter(n => n !== notification));
          }
        },
        error: err => {
          this.notifications$.next(this.notifications);
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  reject(notification: Notification) {
    const payload: InvitePayload = {
      senderId: notification.senderId,
      receiverId: notification.receiverId,
      isAccepted: false
    };
    this._networkService
      .rejectInvite(payload)
      .subscribe({
        next: response => {
          if (response.success) {
            
            this._notificationService.removeNotification(notification.id).subscribe({
              next: response => {
                if(response.success){
                  this.notifications$.next(this.notifications.filter(n => n !== notification));
                }
              },
            })
            this.isLoading = false;
          }
        },
        error: err => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  loadMore() {
    alert('Load more notifications...');
  }
}
