import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { SearchType, SortingType } from '@lib/enums/network.enum';
import { AssociatedUser, ManageCompanyAssociatedUserFilter } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { AssociatedUserTypePipe } from '@lib/pipes/associated-user-type.pipe';
import { CompanyService, ErrorHandlerService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-user',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonComponent,
    TranslateModule,
    CardComponent,
    RouterModule,
    PaginationComponent,
    DropdownModule,
    SkeletonLoaderComponent,
    AssociatedUserTypePipe,
    ConfirmDialogComponent
  ],
  templateUrl: './manage.component.html',
  styleUrl: './manage.component.css',
})
export class ManageComponent implements OnDestroy, OnInit {
  sortingOptions = [
    { name: this.translate.instant('common.ascending'), code: SortingType.AlphabeticAsc },
    { name: this.translate.instant('common.descending'), code: SortingType.AlphabeticDesc },
    { name: this.translate.instant('common.recent'), code: SortingType.RecentlyAdded },
  ];
  accordionOpen = true;
  selectedRole: string | null = null;
  companyId!: string;
  userIdToLeave :string | null = null;
  isLoading = true;
  btnLoadingState = false;
  showConfirmDialog = false;
  showTransferAdminshipConfirmDialog = false;
  searchType = SearchType;
  AssociatedUserType = AssociatedUserType;
  selectedUserType: AssociatedUserType = AssociatedUserType.All;
  selectedSort = this.sortingOptions[0];
  search = '';
  associatedUsers: AssociatedUser[] = [];
  currentPage = 1;
  itemsPerPage = 18;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userRole = storage.getUserRole();
  commonUtils = common;
  activeDropdown: string | null = null;
  currentUserId = storage.getUserId();

  // Dropdown state management
  showRoleChangeMenu = false;
  private closeMenuTimeout: any;
  private isHoveringRoleChange = false;

  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<ManageCompanyAssociatedUserFilter>();

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private _companyService: CompanyService,
    private _notificationService: ErrorHandlerService,
    public translate: TranslateService,
  ) { }

  ngOnInit(): void {
    this.companyId = this.route.snapshot.paramMap.get('id') ?? '';

    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(query => {
          this.isLoading = true;
          this.search = query.searchQuery || '';
          return this._companyService.getCompanyAssociatedUsers(this.getPayload());
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          if (response.success) {
            this.associatedUsers = response.data.data.map((item: AssociatedUser) => ({
              ...item,
            }));
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.associatedUsers = [];
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });

    this.getAssociatedUsers();
  }

  // Dropdown management methods
  toggleDropdown(id: string, event?: Event): void {
    if (event) {
      event.stopPropagation();
    }
    this.activeDropdown = this.activeDropdown === id ? null : id;
    this.showRoleChangeMenu = false;
    this.isHoveringRoleChange = false;
    clearTimeout(this.closeMenuTimeout);
  }

  @HostListener('document:click', ['$event'])
  clickOutside(event: Event): void {
    const target = event.target as HTMLElement;
    const dropdownContainer = target.closest('.dropdown-container');
    const roleChangeMenu = target.closest('.role-change-menu');

    if (!dropdownContainer && !roleChangeMenu && this.activeDropdown) {
      this.activeDropdown = null;
      this.showRoleChangeMenu = false;
      this.isHoveringRoleChange = false;
    }
  }

  onRoleChangeParentMouseEnter(): void {
    clearTimeout(this.closeMenuTimeout);
    this.showRoleChangeMenu = true;
    this.isHoveringRoleChange = true;
  }

  onRoleChangeParentMouseLeave(): void {
    this.isHoveringRoleChange = false;
    if (!this.showRoleChangeMenu) {
      this.closeMenuTimeout = setTimeout(() => {
        if (!this.isHoveringRoleChange) {
          this.showRoleChangeMenu = false;
        }
      }, 200);
    }
  }

  onRoleChangeMenuMouseEnter(): void {
    clearTimeout(this.closeMenuTimeout);
    this.isHoveringRoleChange = true;
    this.showRoleChangeMenu = true;
  }

  onRoleChangeMenuMouseLeave(): void {
    this.isHoveringRoleChange = false;
    this.showRoleChangeMenu = false;
    this.closeMenuTimeout = setTimeout(() => {
      if (!this.isHoveringRoleChange) {
        this.showRoleChangeMenu = false;
      }
    }, 200);
  }

  onDropdownMouseLeave(event: MouseEvent): void {
    const relatedTarget = event.relatedTarget as HTMLElement;
    const isMovingToRoleMenu = relatedTarget?.closest('.role-change-menu');

    if (!isMovingToRoleMenu) {
      this.closeMenuTimeout = setTimeout(() => {
        if (!this.isHoveringRoleChange) {
          this.activeDropdown = null;
          this.showRoleChangeMenu = false;
        }
      }, 200);
    }
  }

  // Other component methods
  getAssociatedUsers(): void {
    this.searchSubject.next(this.getPayload());
  }

  private getPayload(): ManageCompanyAssociatedUserFilter {
    this.selectedUserType = this.selectedRole
      ? AssociatedUserType[this.selectedRole as keyof typeof AssociatedUserType]
      : AssociatedUserType.All;

    return {
      currentUserId: storage.getUserId(),
      companyId: this.companyId,
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      searchQuery: this.search,
      userType: this.selectedUserType,
      sortBy: this.selectedSort.code,
    };
  }

  accept(userId: string): void {
    this.btnLoadingState = true;
    this._companyService.acceptJoinRequest(this.companyId, userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.associatedUsers.map(u => {
            if (userId === u.userId) {
              u.associatedUserType = AssociatedUserType.Member;
            }
          });
          this._notificationService.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('common.userJoinedCompanySuccess'),
          });
          this.btnLoadingState = false;
        },
        error: err => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.userJoinedCompanyError'),
          });
          this.btnLoadingState = false;
        },
      });
  }

  reject(userId: string): void {
    this._companyService.rejectJoinRequest(this.companyId, userId).subscribe({
      next: (response: ApiResponse<boolean>) => {
        if (response.data) {
          this.associatedUsers = this.associatedUsers.filter(u => userId !== u.userId);
          this._notificationService.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('common.userRequestRemovedSuccess'),
          });
        }
      },
      error: err => {
        this._notificationService.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('common.userRequestRemovedError'),
        });
      },
    });
  }
  onPageChange(page: number): void {
    this.currentPage = page;
    this.getAssociatedUsers();
  }

  onSearch(): void {
    this.currentPage = 1;
    this.getAssociatedUsers();
  }

  toggleNetworkType(type: SearchType): void {
    this.isLoading = true;
    this.currentPage = 1;
    this.search = '';
    this.getAssociatedUsers();
  }

  onSort(event: any): void {
    this.selectedSort = event.value;
    this.searchSubject.next(this.getPayload());
    this.getAssociatedUsers();
  }

  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.search = input;
    this.searchSubject.next(this.getPayload());
  }
  
  // remove(userId: string): void {
  //   console.log('Removing user:', userId);
  //   this.associatedUsers = this.associatedUsers.filter(item => item.userId !== userId);
  //   this.totalItems--;
  //   this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  // }

  viewProfile(userId: string): void {
    //console.log('Viewing profile for user:', userId);
  }

  changeRole(userId: string, role: AssociatedUserType): void {
    this.updateUserAssociation(userId, role);
  }

  toggleAccordion(): void {
    this.accordionOpen = !this.accordionOpen;
  }

  selectRole(role: string): void {
    this.selectedRole = this.selectedRole === role ? null : role;
    this.applyFilters();
  }

  isRoleSelected(role: string): boolean {
    return this.selectedRole === role;
  }

  applyFilters(): void {
    this.currentPage = 1;
    this.getAssociatedUsers();
  }

  updateUserAssociation(userId: string, userType: AssociatedUserType): void {
    if (!userType) {
      console.error('No role selected');
      return;
    }

    const params: AssociatedUser = {
      userId: userId,
      companyId: this.companyId,
      associatedUserType: userType,
    };

    this._companyService.updateUserAssociationInCompany(params).subscribe({
      next: response => {
        if (response.success) {
          this.associatedUsers = this.associatedUsers.map((user: AssociatedUser) => {
            if (user.userId === userId) {
              return { ...user, associatedUserType: userType };
            }
            return user;
          });
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.userRoleChangedSuccess') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.userRoleChangedError') });
        }
      },
      error: error => {
        console.error('API error:', error);
      },
    });
  }

  RemoveUserAssociation(userId: string): void {

    this._companyService.RemoveUserAssociationInCompany(userId, this.companyId).subscribe({
      next: response => {
        if (response.success) {
          this.associatedUsers = this.associatedUsers.filter((user: AssociatedUser) => user.userId !== userId);
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.userRoleRemovedSuccess') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.userRoleRemovedError') });
        }
      },
      error: error => {
        console.error('API error:', error);
      },
    });
  }
  openLeaveConfirmation(event: Event, userId: string) {
    event.preventDefault();
    this.showConfirmDialog = true;

    const currentUserId = storage.getUserId();
    const companyId = this.companyId;

    if (this.associatedUsers) {
      // Count admins and check if current user is one
      const admins = this.associatedUsers.filter(u => u.associatedUserType === 1);
      const isCurrentUserAdmin = admins.some(u => u.userId === currentUserId);
      // Count non-admins
      const nonAdmins = this.associatedUsers.filter(u => u.associatedUserType !== 1);

      if (
        currentUserId === userId &&
        isCurrentUserAdmin &&                 // User is admin
        admins.length === 1 &&                 // Only one admin in company
        nonAdmins.length > 0                   // There are other members (non-admin)
      ) {
        this.userIdToLeave = userId;
        this.showTransferAdminshipConfirmDialog = true;
        return;
      }
    }
    // Default behavior, just show leave confirmation
    this.userIdToLeave = userId;
    if(currentUserId === userId) {
      this.showConfirmDialog = true;
    }
    else{
      this.handleLeaveConfirm();
    }
    
  }
  // === DIALOG HANDLERS ===
  handleLeaveConfirm() {
    if (this.userIdToLeave) {
      this.RemoveUserAssociation(this.userIdToLeave);
    }
    if(this.userIdToLeave === storage.getUserId()){
      this.router.navigate(['settings/account']);
    }
    this.closeDialogs();
  }
  handleTransferAdminshipConfirm(){
    this.closeDialogs();
  }
  handleDialogCancel() {
    this.closeDialogs();
    this.showTransferAdminshipConfirmDialog = false;
    this.userIdToLeave = null;
  }
  private closeDialogs() {
    this.showConfirmDialog = false;
    this.activeDropdown = null;
  }
  onBackClick(): void {
    this.router.navigate(['/settings/account']);
  }
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    clearTimeout(this.closeMenuTimeout);
  }
}
