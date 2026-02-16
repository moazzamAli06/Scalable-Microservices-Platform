import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { ClaimRequestDialogComponent } from '@lib/components/shared/claim-request-dialog/claim-request-dialog.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { ClaimData, claimStatus, Company, UserProfile } from '@lib/interfaces';
import { ClaimService, ErrorHandlerService } from '@lib/services';
import { common } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import moment from 'moment';

interface Notification {
  userInfo: UserProfile;
  companyInfo: Company;
  createdOn: string;
  status?: claimStatus;
  actionText: string | 'superAdmin.requests.wantsToClaimCompany';
  type?:string | 'advisor' | 'ecosystem'; // Added to distinguish notification types
}

@Component({
  selector: 'app-requests',
  standalone: true,
  imports: [CommonModule, TranslateModule, ClaimRequestDialogComponent, ButtonComponent, SkeletonLoaderComponent],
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
  isLoading = false;
  pageNumber: number = 1;
  pageSize: number = 10;
  totalRecords: number = 0;
  hasMore: boolean = false;
  selectedNotification?: Notification;

  allNotifications: Notification[] = [];
  advisorNotifications: Notification[] = [];
  ecosystemNotifications: Notification[] = [];

  constructor(private _claimService: ClaimService,private _errorHandler: ErrorHandlerService, private translate: TranslateService) {}

  ngOnInit() {
    this.getPendingClaims(); // Fetch claims on initialization
  }

  ngAfterViewInit() {
    this.updateIndicator();
  }

  getPendingClaims(): void {
    this._claimService.getClaimRequests(this.pageNumber, this.pageSize).subscribe({
      next: (response) => {
        if (response.success && response.data) {
          let notifications = response.data.data.map((claim: ClaimData) => ({
            userInfo: claim.userInfo,
            companyInfo: claim.companyInfo,
            status: claim.status,
            createdOn: claim.createdOn,
            actionText: this.translate.instant('superAdmin.requests.wantsToClaimCompany'),
            type: 'ecosystem', // Mark as ecosystem notification
          }));
          this.ecosystemNotifications.push(...notifications);
          this.pageNumber = response.data.pageNumber;
          this.pageSize = response.data.pageSize;
          this.totalRecords = response.data.totalRecords;
          this.hasMore = this.pageNumber < Math.ceil(this.totalRecords / this.pageSize);
          // Update allNotifications to merge advisor and ecosystem notifications
          this.updateAllNotifications();
          this.isLoading = false; // Reset loading state after fetching
        }
      },
      error: (err) => {
        console.error('Error fetching claim requests:', err);
      },
    });
  }

  loadMore(): void {
      if (this.hasMore && !this.isLoading) {
        this.pageNumber++;
        this.isLoading = true;
        this.getPendingClaims();
      }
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
    this.ecosystemNotifications =  [];
    this.allNotifications =  [];
    this.advisorNotifications = [];
    this.pageNumber = 1;
    this.hasMore = false;
    this.isLoading = true;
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.approveClaimSuccess') });
            } else {
              this._errorHandler.showMessage({ severity: 'Failed to approve claim:', summary: '', detail: this.translate.instant('common.approveClaimError') });
            }
          },
          error: (error) => {
            this._errorHandler.showMessage({ severity: 'Error approving claim:', summary: '', detail: this.translate.instant('common.ErrorWhileApprovingClaim') });
          },
        });
    } else {
       this._errorHandler.showMessage({ severity: 'Missing companyId, userId, or notification', summary: '', detail: this.translate.instant('common.missingDataError') });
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.rejectClaimSuccess') });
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