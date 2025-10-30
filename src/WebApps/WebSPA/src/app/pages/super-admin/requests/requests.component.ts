import { CommonModule } from '@angular/common';
import { Component, ViewChild, ElementRef, OnInit, AfterViewInit } from '@angular/core';
import { ClaimRequestDialogComponent } from '@lib/components/shared/claim-request-dialog/claim-request-dialog.component';
import { ClaimService, ErrorHandlerService } from '@lib/services';
import { common } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { Observable } from 'rxjs';
import moment from 'moment';
import { ClaimRequestResponse, claimStatus, ClaimData, UserProfile, Company } from '@lib/interfaces';

interface Notification {
  userInfo: UserProfile;
  companyInfo: Company;
  createdOn: string;
  status?: claimStatus;
  actionText: string | 'wants to claim the company';
  type?: 'advisor' | 'ecosystem'; // Added to distinguish notification types
}

@Component({
  selector: 'app-requests',
  standalone: true,
  imports: [CommonModule, TranslateModule, ClaimRequestDialogComponent],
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

  allNotifications: Notification[] = [];
  advisorNotifications: Notification[] = [];
  ecosystemNotifications: Notification[] = [];

  constructor(private _claimService: ClaimService,private _errorHandler: ErrorHandlerService) {}

  ngOnInit() {
    this.getPendingClaims(); // Fetch claims on initialization
  }

  ngAfterViewInit() {
    this.updateIndicator();
  }

  getPendingClaims(): void {
    this._claimService.getClaimRequests().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.ecosystemNotifications = response.data.data.map((claim: ClaimData) => ({
            userInfo: claim.userInfo,
            companyInfo: claim.companyInfo,
            status: claim.status,
            createdOn: claim.createdOn,
            actionText: 'wants to claim the company',
            type: 'ecosystem', // Mark as ecosystem notification
          }));
          // Update allNotifications to merge advisor and ecosystem notifications
          this.updateAllNotifications();
        }
      },
      error: (err) => {
        console.error('Error fetching claim requests:', err);
      },
    });

    // TODO: Fetch advisor notifications if they come from a different API
    // Example:
    // this._claimService.getAdvisorClaims().subscribe({
    //   next: (response) => {
    //     if (response.success && response.data) {
    //       this.advisorNotifications = response.data.data.map((claim: ClaimData) => ({
    //         id: claim.id,
    //         userInfo: claim.userInfo,
    //         companyInfo: claim.companyInfo,
    //         status: claim.status,
    //         createdOn: claim.createdOn,
    //         actionText: 'wants to claim advisor role',
    //         type: 'advisor',
    //       }));
    //       this.updateAllNotifications();
    //     }
    //   },
    //   error: (err) => {
    //     console.error('Error fetching advisor claims:', err);
    //   },
    // });
  }

  // Helper method to merge advisor and ecosystem notifications
  private updateAllNotifications(): void {
    this.allNotifications = [
      ...this.advisorNotifications,
      ...this.ecosystemNotifications,
    ].sort((a, b) => moment(b.createdOn).diff(moment(a.createdOn))); // Sort by date, newest first
  }

  setTab(index: number) {
    this.searchType = index;
    this.updateIndicator();
    // Optionally refresh data based on tab
    if (index === 2 || index === 0) {
      this.getPendingClaims(); // Refresh ecosystem claims
    }
    // TODO: Refresh advisor claims if needed for index === 1 or 0
  }

  getIndicatorStyle() {
    const tabElement = this.getActiveTabElement();
    if (tabElement) {
      const { offsetLeft, offsetWidth } = tabElement.nativeElement;
      return {
        left: `${offsetLeft}px`,
        width: `${offsetWidth}px`,
      };
    }
    return { left: '0px', width: '0px' };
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
        return this.allNotifications; // Return merged notifications for "All" tab
    }
  }

  openClaimDialog(notification: Notification) {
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
    if (this.selectedNotification && this.selectedNotification.companyInfo?.id && this.selectedNotification.userInfo?.id) {
      this._claimService
        .updateClaimStatus(
          this.selectedNotification.companyInfo.id,
          this.selectedNotification.userInfo.id,
          claimStatus.ACCEPTED
        )
        .subscribe({
          next: (response) => {
            if (response.success) {
              this.isDialogVisible = false;
              // Remove from relevant lists based on notification type
              if (this.selectedNotification?.type === 'ecosystem') {
                this.ecosystemNotifications = this.ecosystemNotifications.filter(
                (n) =>
                  !(
                    n.userInfo.id === this.selectedNotification!.userInfo.id &&
                    n.companyInfo.id === this.selectedNotification!.companyInfo.id
                  )
              );
              } else if (this.selectedNotification?.type === 'advisor') {
                this.advisorNotifications = this.advisorNotifications.filter(
                (n) =>
                  !(
                    n.userInfo.id === this.selectedNotification!.userInfo.id &&
                    n.companyInfo.id === this.selectedNotification!.companyInfo.id
                  )
              );
              }
              // Update allNotifications
              this.allNotifications = this.allNotifications.filter(
              (n) =>
                !(
                  n.userInfo.id === this.selectedNotification!.userInfo.id &&
                  n.companyInfo.id === this.selectedNotification!.companyInfo.id
                )
            );
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
            } else {
              this._errorHandler.showMessage({ severity: 'Failed to approve claim:', summary: '', detail: response.message });
            }
          },
          error: (error) => {
            this._errorHandler.showMessage({ severity: 'Error approving claim:', summary: '', detail: error.message });
          },
        });
    } else {
       this._errorHandler.showMessage({ severity: 'Missing companyId, userId, or notification', summary: '', detail: '' });
    }
  }

  rejectClaim(notification?: Notification) {
    if (notification) {
      this.selectedNotification = notification;
    }
    if (this.selectedNotification && this.selectedNotification.companyInfo?.id && this.selectedNotification.userInfo?.id) {
      this._claimService
        .updateClaimStatus(
          this.selectedNotification.companyInfo.id,
          this.selectedNotification.userInfo.id,
          claimStatus.REJECTED
        )
        .subscribe({
          next: (response) => {
            if (response.success) {
              this.isDialogVisible = false;
              // Remove from relevant lists based on notification type
              if (this.selectedNotification?.type === 'ecosystem') {
                this.ecosystemNotifications = this.ecosystemNotifications.filter(
                (n) =>
                  !(
                    n.userInfo.id === this.selectedNotification!.userInfo.id &&
                    n.companyInfo.id === this.selectedNotification!.companyInfo.id
                  )
              );
              } else if (this.selectedNotification?.type === 'advisor') {
                this.advisorNotifications = this.advisorNotifications.filter(
                (n) =>
                  !(
                    n.userInfo.id === this.selectedNotification!.userInfo.id &&
                    n.companyInfo.id === this.selectedNotification!.companyInfo.id
                  )
              );
              }
              // Update allNotifications
              this.allNotifications = this.allNotifications.filter(
              (n) =>
                !(
                  n.userInfo.id === this.selectedNotification!.userInfo.id &&
                  n.companyInfo.id === this.selectedNotification!.companyInfo.id
                )
            );
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
            } else {
              console.error('Failed to reject claim:', response.message);
            }
          },
          error: (error) => {
            console.error('Error rejecting claim:', error);
          },
        });
    } else {
      console.error('Missing companyId, userId, or notification');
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