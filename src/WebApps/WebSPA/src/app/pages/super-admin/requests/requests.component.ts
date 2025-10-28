import { CommonModule } from '@angular/common';
import { Component, ViewChild, ElementRef, OnInit, AfterViewInit } from '@angular/core';
import { ClaimRequestDialogComponent } from '@lib/components/shared/claim-request-dialog/claim-request-dialog.component';
import { ClaimService } from '@lib/services';
import { common } from '@lib/utils';
import { Observable } from 'rxjs';
import moment from 'moment';
import { ClaimRequestResponse, claimStatus, ClaimData, UserProfile, Company } from '@lib/interfaces';

interface Notification {
  userInfo: UserProfile;
  companyInfo: Company;
  createdOn: string;
  status?: claimStatus;
  actionText: string | 'wants to claim the company';
}

@Component({
  selector: 'app-requests',
  standalone: true,
  imports: [CommonModule, ClaimRequestDialogComponent],
  templateUrl: './requests.component.html',
  styleUrl: './requests.component.css',
})
export class RequestsComponent implements OnInit, AfterViewInit {
  searchType: number = 0;
  commonUtils = common;
  @ViewChild('tabAll') tabAll!: ElementRef;
  @ViewChild('tabAdvisor') tabAdvisor!: ElementRef;
  @ViewChild('tabEcosystem') tabEcosystem!: ElementRef;
  isDialogVisible = false;
  selectedNotification?: Notification;

  // Dummy data for notifications
  allNotifications: Notification[] = [
  ];

  advisorNotifications: Notification[] = [
  ];

  ecosystemNotifications: Notification[] = [
  ];

  constructor(private _claimService: ClaimService) { }

  ngOnInit() { }

  ngAfterViewInit() {
    // Ensure the indicator is positioned correctly on initial load
    this.updateIndicator();
    //this.getpendingClaims();
  }

  getpendingClaims(): void {
    this._claimService.getClaimRequests().subscribe({
      next: response => {
        if (response.success) {
          if (response.data) {
            this.ecosystemNotifications = response.data.data.map((claim: ClaimData) => ({
              userInfo: claim.userInfo,
              companyInfo: claim.companyInfo,
              status: claim.status,
              createdOn: claim.createdOn,
              actionText: 'wants to claim the company'
            }));
          }
        }
      },
      error: err => {
        console.error('Error fetching user profile:', err);
      },
    });
  }

  setTab(index: number) {
    this.searchType = index;
    this.getpendingClaims();
    this.updateIndicator();
  }

  getIndicatorStyle() {
    const tabElement = this.getActiveTabElement();
    if (tabElement) {
      const { offsetLeft, offsetWidth } = tabElement.nativeElement;
      return {
        left: `${offsetLeft}px`,
        width: `${offsetWidth}px`
      };
    }
    return { left: '0px', width: '0px' }; // Fallback
  }

  private getActiveTabElement(): ElementRef | null {
    switch (this.searchType) {
      case 0:
        return this.tabAll;
      case 1:
        return this.tabAdvisor;
      case 2:
        return this.tabEcosystem;
      default:
        return null;
    }
  }

  private updateIndicator() {
    // Force Angular to update the view
    setTimeout(() => {
      this.getIndicatorStyle();
    }, 0);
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
    if (notification) {
      this.selectedNotification = notification;
      this.isDialogVisible = true;
    }
  }

  closeDialog() {
    this.isDialogVisible = false;
  }

  approveClaim(notification?: Notification) {
    if (notification) {
      this.selectedNotification = notification;
    }
    if (this.selectedNotification) {
      this._claimService
        .updateClaimStatus(this.selectedNotification.companyInfo?.id, this.selectedNotification.userInfo?.id, claimStatus.ACCEPTED)
        .subscribe({
          next: (response) => {
            if (response.success) {
              // Assuming ApiResponse has a success property
              this.isDialogVisible = false;
              this.ecosystemNotifications = this.ecosystemNotifications.filter(
              (n) => n !== this.selectedNotification
            );

            } else {
              console.error('Failed to approve claim:', response.message);
            }
          },
          error: (error) => {
            console.error('Error approving claim:', error);
          },
        });
    } else {
      console.error('Missing companyId or userId');
    }
  }

  rejectClaim(notification?: Notification) {
    if (notification) {
      this.selectedNotification = notification;
    }
    if (this.selectedNotification) {
      this._claimService
        .updateClaimStatus(this.selectedNotification.companyInfo?.id, this.selectedNotification.userInfo?.id, claimStatus.REJECTED)
        .subscribe({
          next: (response) => {
            if (response.success) {
              // Assuming ApiResponse has a success property
              this.isDialogVisible = false;
              this.ecosystemNotifications = this.ecosystemNotifications.filter(
              (n) => n !== this.selectedNotification
            );
            } else {
              console.error('Failed to approve claim:', response.message);
            }
          },
          error: (error) => {
            console.error('Error approving claim:', error);
          },
        });
    } else {
      console.error('Missing companyId or userId');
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
}
