import { CommonModule } from '@angular/common';
import { Component, HostListener, inject, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { MemberCardComponent } from '@lib/components/shared/member-card/member-card.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { countries } from '@lib/constants';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { AssociatedUser, claimStatus, Company, CompanyResponse, Interest, InvitePayload, UserProfile, UserProfileData } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { ClaimService, CompanyService, ErrorHandlerService, JoinRequestService, MessagingService, NetworkService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Observable, Subject, takeUntil } from 'rxjs';


@Component({
  standalone: true,
  imports: [
    CommonModule,
    CardComponent,
    RouterModule,
    SkeletonLoaderComponent,
    ButtonComponent,
    TranslateModule,
    FormsModule,
    CompanyCardComponent,
    MemberCardComponent,
    ConfirmDialogComponent,
  ],
  templateUrl: './account.component.html',
  styleUrl:'./account.component.scss'
})
export class AccountComponent implements OnInit, OnDestroy {
  userService = inject(UserService);
  _currentUserProfile: UserProfile | null = null;
  isProfileLoaded = false;
  isDropdownOpen: boolean = false;
  sensitiveProfileFields = SensitiveProfileFields;
  currentProfileUrl = '/settings/account/';
  editBusinessProfileUrl = '/settings/add-business/';
  editHoldingProfileUrl = '/settings/add-holding/';
  data$!: Observable<UserProfile & { userInterests: string[]; availableInterests: Interest[] }>;
  selectedInterestIds: string[] = [];
  userProfileData: UserProfileData | null = null;
  private destroy$ = new Subject<void>();
  isPublicProfile = false;
  btnLoadingState = false;
  commonUtils = common;
  showConfirmDialog = false;
  showDeclineClaimConfirmDialog = false;
  showDeclineJoinRequestConfirmDialog = false;
  showTransferAdminshipConfirmDialog = false;
  editPositionState = false;
  positionInputValue: string = '';
  isLoading = false;
  isLoadingCompanies = false;
  pageNumber: number = 1;
  pageSize: number = 10;
  totalRecords: number = 0;
  hasMore: boolean = false;
  paginatedCompanies: any[] = [];
  companyIdToLeave: string | null = null;
  activeDropdown: string | null = null;
currentUserId: string = storage.getUserId();
currentUserProfileLink: string | null = '/settings/account';

  // Dropdown state management
  private closeMenuTimeout: any;

  constructor(
    private _userService: UserService,
    private _companyService: CompanyService,
    private _claimService: ClaimService,
    private _joinRequestService: JoinRequestService,
    private _notificationService: ErrorHandlerService,
    private route: ActivatedRoute,
    private router: Router,
    private _networkService: NetworkService,
    private _messagingService: MessagingService,
    private translate: TranslateService,
  ) { }

  ngOnInit(): void {
    this._currentUserProfile = storage.getUserInfo();
    this.route.paramMap.subscribe(params => {
      const userId = params.get('id');
      this.userService.user$.subscribe(user => {
        this._currentUserProfile = user;
      });

      if (!this._currentUserProfile) {
        this.userService.getUserProfileInfo(storage.getUserId()).subscribe();
      }
      if (userId) {
        this.isPublicProfile = true;
        this.isProfileLoaded = false;
        this.userProfileData = null;
        this.userPublicProfile(userId);
      } else {
        this.accountDetails(storage.getUserId());
      }
    });
  }

  userPublicProfile(userId: string): void {
    this._userService
      .getUserPublicProfile(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.userProfileData = response.data;
            // Sort companies to show default position company first
            if (this.userProfileData?.businessCompanies?.data) {
              this.sortCompaniesByDefault(userId);
            }
            this.isProfileLoaded = true;
            this.isLoading = false;
          }
        },
        error: err => {
          console.error('Error fetching user profile:', err);
          this.isLoading = false;
        },
      });
  }

  accountDetails(userId: string): void {
    this._userService
      .getUserProfile(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.userProfileData = {
              ...this.userProfileData,
              interests: response.data.interests as Interest[],
              userInterests: response.data.userInterests,
              userInfo: response.data.userInfo,
              businessCompanies: { data: [], totalRecords: 0, pageSize: this.pageSize, pageNumber: 0 },
              holdingCompany: response.data.holdingCompany,
            };
            this.processCompanies(response.data.businessCompanies, userId);
            if (response.data?.businessCompanies)
              if (response.data?.holdingCompany)
                this.editHoldingProfileUrl = '/settings/edit-holding/'.concat(response.data?.holdingCompany?.id);
            this.getSelectedInterests();
            this.isProfileLoaded = true;
            this.isLoading = false;
          }
        },
        error: err => {
          console.error('Error fetching user profile:', err);
          this.isLoading = false;
        },
      });
  }

  loadMore(): void {
    if (this.hasMore && !this.isLoading) {
      this.isLoadingCompanies = true;
      this.pageNumber++;
      this._userService
        .getUserCompanies(storage.getUserId(), this.pageNumber, this.pageSize)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: (response: CompanyResponse) => {
            this.processCompanies(response, storage.getUserId());
            this.isLoading = false;
            this.isLoadingCompanies = false;
          },
          error: error => {
            console.error('Error loading more companies:', error);
            this.isLoading = false;
            this.isLoadingCompanies = false;
          },
        });
    }
  }

  getSelectedInterests(): void {
    this.selectedInterestIds = this.userProfileData
      ? this.userProfileData.userInterests.map(userInterest => userInterest.interestId)
      : [];
  }

  onSelectedInterests(interestsIds: string[]): void {
    this._userService
      .saveUserInterests(storage.getUserId(), interestsIds)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.changesSavedSuccessfully') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.changesSavedError') });
        }
      });
  }

  getCountryName(countryCode: string): string {
    const country = countries.find(c => c.code === countryCode);
    return country ? country.name : '';
  }

  onSelectedOption(event: { option: number; for: number }): void {
    this._userService
      .updateProfileFieldVisibility(storage.getUserId(), event.for, event.option)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.changesSavedSuccessfully') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.changesSavedError') });
        }
      });
  }

  sendInvite(userId: string): void {
    this.btnLoadingState = true;
    const payload: InvitePayload = {
      senderId: storage.getUserId(),
      receiverId: userId,
      isAccepted: false,
    };
    this._networkService
      .sendInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response) {
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.inviteSuccess') });
            if (this.userProfileData) {
              this.userProfileData.userInfo.status = 2;
            }
            this.btnLoadingState = false;
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.inviteError') });
        },
      });
  }

  accept(userId: string): void {
    this.btnLoadingState = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: true,
    };
    this._networkService
      .acceptInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.acceptSuccess') });
            this.btnLoadingState = false;
            this.userPublicProfile(userId);
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.acceptError') });
        },
      });
  }

  reject(userId: string): void {
    this.btnLoadingState = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: false,
    };
    this._networkService
      .rejectInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.rejectSuccess') });
            if (this.userProfileData) {
              this.userProfileData.userInfo.status = 0;
              this.userPublicProfile(userId);
            }
            this.btnLoadingState = false;
          }
        },
        error: err => {
          this.btnLoadingState = false;
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.rejectError') });
        },
      });
  }

  isCurrentUserCompanyOwnerOrAdmin(companyId: string): boolean {
    const currentUserId = storage.getUserId();
    if (!this.userProfileData) {
      return false;
    }

    const businessCompany = (this.userProfileData.businessCompanies?.data || []).find(
      company => company.id === companyId,
    );
    if (businessCompany) {
      if (businessCompany.isAdmin) {
        return true;
      }
      const associatedUser = businessCompany.associatedUsers?.find(user => user.userId === currentUserId);
      if (associatedUser?.associatedUserType === 1) {
        // 1 represents Admin
        return true;
      }
    }
    return false;
  }

  openChat(user: any): void {
    this._messagingService.setActiveUser(user);
  }

  cancelClaimRequestConfirmation(event: Event, companyId: string): void {
    event.preventDefault();
    this.companyIdToLeave = companyId;
    this.showDeclineClaimConfirmDialog = true;
  }

  handleLeaveConfirm(): void {
    if (this.companyIdToLeave) {
      this.leaveCompany(this.companyIdToLeave);
    }
    this.showConfirmDialog = false;
    this.companyIdToLeave = null;
  }

  handleDeclineClaimConfirm(): void {
    if (this.companyIdToLeave) {
      this.declineCompanyClaim(this.companyIdToLeave);
    }
    this.showConfirmDialog = false;
    this.companyIdToLeave = null;
  }
  handleDeclineJoinRequestConfirm(): void {
    this.showDeclineJoinRequestConfirmDialog = false;
     if (this.companyIdToLeave) {
      this.declineCompanyJoinRequest(this.companyIdToLeave);
    }
    this.showConfirmDialog = false;
    this.companyIdToLeave = null;
  }

  handleTransferAdminshipConfirm(): void {
    this.router.navigate(['/settings/account/manage/'.concat(this.companyIdToLeave || '')]);
  }
  handleDialogCancel(): void {
    this.showConfirmDialog = false;
    this.showDeclineClaimConfirmDialog = false;
    this.showTransferAdminshipConfirmDialog = false;
    this.companyIdToLeave = null;
  }

  leaveCompany(companyId: string): void {
    const company = this.userProfileData?.businessCompanies?.data.find(item => item.id === companyId);
    if (company) {
      this._companyService.RemoveUserAssociationInCompany(storage.getUserId(), companyId).subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.data) {
            if (this.userProfileData && this.userProfileData.businessCompanies) {
              this.userProfileData.businessCompanies.data = this.userProfileData.businessCompanies.data.filter(
                (item: any) => item.id !== companyId,
              );
              this.totalRecords -= 1;
              this.hasMore = this.pageNumber < Math.ceil(this.totalRecords / this.pageSize);
              this._notificationService.showMessage({
                severity: 'success',
                summary: 'Success',
                detail: this.translate.instant('common.leftCompanySuccess'),
              });
            }
          }
        },
        error: err => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.leftCompanyError'),
          });
        },
      });
    }
  }

  declineCompanyClaim(companyId: string): void {
    const company = this.userProfileData?.businessCompanies?.data.find(item => item.id === companyId);
    if (company) {
      this._claimService.updateClaimStatus(companyId, storage.getUserId(), claimStatus.REJECTED).subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.success && response.data) {
            if (this.userProfileData && this.userProfileData.businessCompanies) {
              this.userProfileData.businessCompanies.data = this.userProfileData.businessCompanies.data.filter(
                (item: any) => item.id !== companyId
              );
              this.showDeclineClaimConfirmDialog = false;
              this._notificationService.showMessage({
                severity: 'success',
                summary: 'Success',
                detail: this.translate.instant('common.claimDeclineSuccess'),
              });
            }
          }
        },
        error: err => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.claimDeclineError'),
          });
        },
      });
    }
  }

  declineCompanyJoinRequest(companyId: string): void {
    const company = this.userProfileData?.businessCompanies?.data.find(item => item.id === companyId);
    if (company) {
      this._joinRequestService.updateJoinRequestStatus(companyId, storage.getUserId(), claimStatus.REJECTED).subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.success && response.data) {
            if (this.userProfileData && this.userProfileData.businessCompanies) {
              this.userProfileData.businessCompanies.data = this.userProfileData.businessCompanies.data.filter(
                (item: any) => item.id !== companyId
              );
              this.showDeclineJoinRequestConfirmDialog = false;
              this._notificationService.showMessage({
                severity: 'success',
                summary: 'Success',
                detail: this.translate.instant('common.joinDeclineSuccess'),
              });
            }
          }
        },
        error: err => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.joinDeclineError'),
          });
        },
      });
    }
  }
  
  editPosition(): void {
    this.editPositionState = true;
  }

  private processCompanies(businessCompanies: CompanyResponse | undefined, userId: string): void {
  if (businessCompanies?.data) {
    businessCompanies.data.forEach((company: Company) => {
      // Determine if current user can edit (Admin or SuperAdmin)
      company.canEdit = company.associatedUsers?.some(
        (user: AssociatedUser) =>
          user.userId === userId &&
          (user.associatedUserType === AssociatedUserType.Admin ||
           user.associatedUserType === AssociatedUserType.SuperAdmin)
      ) ?? false;

      // Filter associatedUsers:
      // - Always include the current user
      // - Exclude other SuperAdmins (but keep current user even if SuperAdmin)
      company.associatedUsers = company.associatedUsers?.filter((user: AssociatedUser) => {
        const isCurrentUser = user.userId === userId;
        const isOtherSuperAdmin =
          user.associatedUserType === AssociatedUserType.SuperAdmin && !isCurrentUser;

        return !isOtherSuperAdmin;
      }) ?? [];
    });

    // Append to existing list
    const sortedCompanies = [...businessCompanies.data].sort((a, b) => {
      return this.compareCompaniesByDefault(a, b, userId);
    });

    this.userProfileData!.businessCompanies!.data.push(...sortedCompanies);
    // Re-sort all companies to ensure default is always first
    this.sortCompaniesByDefault(userId);
    
    this.pageNumber = businessCompanies.pageNumber;
    this.totalRecords = businessCompanies.totalRecords;
    this.hasMore = this.pageNumber < Math.ceil(this.totalRecords / this.pageSize);
  }
}

  /**
   * Helper method to compare two companies by default position
   * Returns -1 if a should come before b, 1 if b should come before a, 0 if equal
   */
  private compareCompaniesByDefault(a: Company, b: Company, userId: string): number {
    const aHasDefault = a.associatedUsers?.some(
      (user: AssociatedUser) => user.userId === userId && user.isDefault
    ) ?? false;
    const bHasDefault = b.associatedUsers?.some(
      (user: AssociatedUser) => user.userId === userId && user.isDefault
    ) ?? false;
    
    if (aHasDefault && !bHasDefault) return -1;
    if (!aHasDefault && bHasDefault) return 1;
    return 0;
  }

  /**
   * Sort companies array to ensure default position company is always first
   */
  private sortCompaniesByDefault(userId: string): void {
    if (this.userProfileData?.businessCompanies?.data) {
      this.userProfileData.businessCompanies.data.sort((a, b) => {
        return this.compareCompaniesByDefault(a, b, userId);
      });
    }
  }

  /**
   * Called when default position is changed in member-card component
   * Re-sorts companies to ensure default company is first
   */
  onDefaultPositionChanged(): void {
    const userId = storage.getUserId();
    this.sortCompaniesByDefault(userId);
  }

  // Dropdown management methods
  toggleDropdown(id: string, event?: Event): void {
    if (event) {
      event.stopPropagation();
    }
    this.activeDropdown = this.activeDropdown === id ? null : id;
    clearTimeout(this.closeMenuTimeout);
  }
  closeDropdown(): void {
    this.isDropdownOpen = false;
  }
  @HostListener('document:click', ['$event'])
  clickOutside(event: Event): void {
    const target = event.target as HTMLElement;
    const dropdownContainer = target.closest('.dropdown-container');
    const roleChangeMenu = target.closest('.role-change-menu');

    if (!dropdownContainer && !roleChangeMenu && this.activeDropdown) {
      this.activeDropdown = null;
    }
  }

  navigateToProfile(event: Event): void {
    if (this.currentProfileUrl === '/settings/account') {
      event.preventDefault(); // Prevent default router navigation
      window.location.reload(); // Trigger full page refresh after navigation
    }
  }
  openBroadcast(event: Event): void {
  event.stopPropagation();
  // TODO: implement broadcast modal / action
  //console.log('Broadcast clicked for company', this.companyIdToLeave);
}
getCurrentUserRole() {
  //console.log(this.userProfileData?.userInfo);
  // return this.userProfileData?.userInfo?.isAdmin || false;
}


  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

}
