import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { SearchType, SortingType } from '@lib/enums/network.enum';
import { AssociatedUser, ManageCompanyAssociatedUserFilter } from '@lib/interfaces';
import { AssociatedUserTypePipe } from '@lib/pipes/associated-user-type.pipe';
import { ErrorHandlerService, CompanyService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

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
  ],
  templateUrl: './manage.component.html',
  styleUrl: './manage.component.css',
})
export class ManageComponent implements OnDestroy, OnInit {
  sortingOptions = [
    { name: 'Ascending', code: SortingType.AlphabeticAsc },
    { name: 'Descending', code: SortingType.AlphabeticDesc },
    { name: 'Recent', code: SortingType.RecentlyAdded },
  ];
  // Single accordion state for "By roles"
  accordionOpen = true;
  // Track selected role (only one can be selected)
  selectedRole: string | null = null;
  companyId!: string; // Holds the ID from the route
  isLoading = true;
  searchType = SearchType;
  AssociatedUserType = AssociatedUserType; // Expose enum to template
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

  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<ManageCompanyAssociatedUserFilter>();

  constructor(
    private route: ActivatedRoute,
    private _companyService: CompanyService,
    private _errorHandler: ErrorHandlerService,
  ) {}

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
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });

    this.getAssociatedUsers();
  }

  getAssociatedUsers(): void {
    this.searchSubject.next(this.getPayload());
  }

  private getPayload(): ManageCompanyAssociatedUserFilter {
    this.selectedUserType = this.selectedRole
      ? AssociatedUserType[this.selectedRole as keyof typeof AssociatedUserType]
      : AssociatedUserType.All;

    return {
      companyId: this.companyId,
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      searchQuery: this.search,
      userType: this.selectedUserType,
      sortBy: this.selectedSort.code,
    };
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

  toggleDropdown(id: string): void {
    this.activeDropdown = this.activeDropdown === id ? null : id;
  }

  @HostListener('document:click', ['$event'])
  clickOutside(event: Event) {
    const dropdownContainer = (event.target as HTMLElement).closest('.dropdown-container');
    if (!dropdownContainer && this.activeDropdown) {
      this.activeDropdown = null;
    }
  }

  remove(userId: string): void {
    // Implement your remove logic here
    console.log('Removing user:', userId);
    // You might want to call a service to remove the user from the network
    // Then update the networkRecords array
    this.associatedUsers = this.associatedUsers.filter(item => item.userId !== userId);
    this.totalItems--;
    this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  }

  assignAdvisor(userId: string): void {
    // Implement your assign advisor logic here
    console.log('Assigning advisor to user:', userId);
    // You might want to call a service to assign an advisor
    // Then update the networkRecords array
    this.associatedUsers = this.associatedUsers.map(item => {
      if (item.userId === userId) {
        return {
          ...item,
        };
      }
      return item;
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
  viewProfile(userId: string): void {
    // Navigate to user profile or show profile modal
    console.log('Viewing profile for user:', userId);
  }

  changeRole(userId: string, role: AssociatedUserType): void {
    this.updateUserAssociation(userId, role);
  }

  // Toggle accordion visibility
  toggleAccordion(): void {
    this.accordionOpen = !this.accordionOpen;
  }

  // Select a single role
  selectRole(role: string): void {
    if (this.selectedRole === role) {
      // Deselect if clicking the same role
      this.selectedRole = null;
    } else {
      // Select the new role
      this.selectedRole = role;
    }
    this.applyFilters();
  }

  // Check if a role is selected
  isRoleSelected(role: string): boolean {
    return this.selectedRole === role;
  }

  // Apply filters (you'll need to implement this)
  applyFilters(): void {
    this.currentPage = 1;
    this.getAssociatedUsers();
  }

  updateUserAssociation(userId: string, userType: AssociatedUserType): void {
    if (!userType) {
      console.error('No role selected');
      return;
    }

    // Construct params object with all required AssociatedUser properties
    const params: AssociatedUser = {
      userId: userId,
      companyId: this.companyId,
      associatedUserType: userType
    };

    this._companyService.updateUserAssociationInCompany(params).subscribe({
      next: (response) => {
        if (response.success) {
          console.log('User association updated:', response.data);
          // Handle success (e.g., show success message, update UI)
        } else {
          console.error('Update failed:', response.message);
          // Handle failure (e.g., show error message)
        }
      },
      error: (error) => {
        console.error('API error:', error);
        // Handle error (e.g., show error message)
      }
    });
  }
}
