import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-notification',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notification.component.html',
  styleUrls: ['./notification.component.css']
})
export class NotificationComponent {
  isNotificationTabOpen = false;
  activeTab: 'all' | 'unread' = 'all';

  notifications = [
    {
      image: 'assets/images/boy.png',
      message: 'Maria Latin has sent you an invite to chat.',
      time: 'Just now',
      actions: true,
      unread: true,
    },
    {
      image: 'assets/images/user2.jpg',
      message: 'Albert White has sent you a new message.',
      time: '12m ago',
      actions: false,
      unread: true,
    },
    {
      image: 'assets/images/recommended.jpg',
      message: 'You have been recommended Modernising the formalities based on your interest.',
      time: '16h ago',
      actions: false,
      unread: false,
    },
    {
      image: 'assets/images/user3.jpg',
      message: 'You have been assigned an advisor.',
      time: '2d ago',
      actions: false,
      unread: false,
    },
    {
      image: 'assets/images/user4.jpg',
      message: 'Julia Robert has sent you a new message.',
      time: '2d ago',
      actions: false,
      unread: false,
    },
  ];

  unreadCount = this.notifications.filter((n) => n.unread).length;

  get filteredNotifications() {
    if (this.activeTab === 'all') {
      return this.notifications;
    }
    return this.notifications.filter((n) => n.unread);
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
    this.updateUnreadCount();
  }

  accept(notification: any) {
    alert(`Accepted: ${notification.message}`);
    notification.unread = false; // Mark as read
    this.updateUnreadCount();
  }

  reject(notification: any) {
    alert(`Rejected: ${notification.message}`);
    notification.unread = false; // Mark as read
    this.updateUnreadCount();
  }

  loadMore() {
    alert('Load more notifications...');
  }

  private updateUnreadCount() {
    this.unreadCount = this.notifications.filter((n) => n.unread).length;
  }
}
