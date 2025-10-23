import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ClaimRequestDialogComponent } from '@lib/components/shared/claim-request-dialog/claim-request-dialog.component';

interface Notification {
  name: string;
  request: string;
  date: string;
  email?: string;
  image: string;
  actionText: string;
  company?: string;
}

@Component({
  selector: 'app-requests',
  standalone: true,
  imports: [CommonModule, ClaimRequestDialogComponent],
  templateUrl: './requests.component.html',
  styleUrl: './requests.component.css',
})
export class RequestsComponent {
  searchType: number = 0;
  isDialogVisible = false;
  selectedNotification?: Notification;

  // Dummy data for notifications
  allNotifications: Notification[] = [
    {
      name: 'Lisa Simon',
      request: 'wants to be an advisor.',
      date: '12 March',
      image: 'assets/images/lisa.jpg',
      actionText: 'View profile',
    },
    {
      name: 'Andrew Steva',
      request: 'wants to be an advisor.',
      date: '12 March',
      image: 'assets/images/andrew.jpg',
      actionText: 'View profile',
    },
    {
      name: 'Albert White',
      request: 'wants to claim the company',
      company: 'People Ventures',
      date: '12 March',
      email: 'aw@peopleventures.com',
      image: 'assets/images/albert.jpg',
      actionText: 'View details',
    },
  ];

  advisorNotifications: Notification[] = [
    {
      name: 'Lisa Simon',
      request: 'wants to be an advisor.',
      date: '12 March',
      image: 'assets/images/lisa.jpg',
      actionText: 'View profile',
    },
    {
      name: 'Andrew Steva',
      request: 'wants to be an advisor.',
      date: '12 March',
      image: 'assets/images/andrew.jpg',
      actionText: 'View profile',
    },
  ];

  ecosystemNotifications: Notification[] = [
    {
      name: 'Albert White',
      request: 'wants to claim the company',
      company: 'People Ventures',
      date: '12 March',
      email: 'aw@peopleventures.com',
      image: 'assets/images/albert.jpg',
      actionText: 'View details',
    },
  ];

  setTab(type: number): void {
    this.searchType = type;
  }

  getNotifications(): Notification[] {
    switch (this.searchType) {
      case 1:
        return this.advisorNotifications;
      case 2:
        return this.ecosystemNotifications;
      default:
        return this.allNotifications;
    }
  }
   openClaimDialog(notification: Notification) {
    // ✅ Only open dialog if this is a claim request
    if (notification.request.includes('claim')) {
      this.selectedNotification = notification;
      this.isDialogVisible = true;
    }
  }

  closeDialog() {
    this.isDialogVisible = false;
  }

  approveClaim() {
    alert(`Approved claim for ${this.selectedNotification?.company}`);
    this.isDialogVisible = false;
  }

  rejectClaim() {
    alert(`Rejected claim for ${this.selectedNotification?.company}`);
    this.isDialogVisible = false;
  }
}
