import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FiltersComponent } from '@lib/components/shared/filters/filters.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { SearchType, SortingType, SubscriptionType } from '@lib/enums/network.enum';
import { UserRole } from '@lib/enums/user-role.enum';
import { ConnectedUser, Filter, NetworkItem, NetworkPayload } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

// Define a union type for all possible network view types
type NetworkViewType = SearchType | SubscriptionType;

@Component({
  selector: 'app-user',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonComponent,
    TranslateModule,
    FiltersComponent,
    CardComponent,
    RouterModule,
    PaginationComponent,
    DropdownModule,
    SkeletonLoaderComponent,
  ],
  templateUrl: './user.component.html',
  styleUrl: './user.component.css',
})
export class UserComponent implements OnDestroy, OnInit {
  sortingOptions = [
    { name: 'Descending', code: SortingType.AlphabeticDesc },
    { name: 'Ascending', code: SortingType.AlphabeticAsc },
    { name: 'Recent', code: SortingType.RecentlyAdded },
  ];
  isLoading = true;
  searchType = SearchType;
  subscriptiontype = SubscriptionType;
  selectedFilters: Filter[] = [];
  filters = [
    { title: 'Position', showInput: true, options: ['CEO', 'CTO', 'Developer'] },
  ];
  selectedSort = this.sortingOptions[0];
  networkType: NetworkViewType = SearchType.Community; // Updated to use the union type
  search = '';
  btnLoadingState: Record<string, boolean> = {};
  networkRecords: NetworkItem[] | ConnectedUser[] = [];
  currentPage = 1;
  itemsPerPage = 24;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userRoles = UserRole;
  userRole = storage.getUserRole();
  commonUtils = common;
  activeDropdown: string | null = null;
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<NetworkPayload>();

  constructor(
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _messagingService: MessagingService,
  ) {}

  onPageChange(page: number): void {
    this.currentPage = page;
    this.getNetworks();
    this.searchSubject.next(this.getPayload());
  }

  onFilterChange(filter: Filter[]): void {
    this.selectedFilters = filter;
  }

  ngOnInit(): void {
    if (this.userRole === this.userRoles.Advisor) {
      this.networkType = SearchType.Entrepreneur;
    }
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(query => {
          this.isLoading = true;
          this.search = query.query || '';
          if (this.networkType === SearchType.Entrepreneur) {
            return this._networkService.getAdvisorEntrepreneurs(this.getPayload());
          } else {
            return this._networkService.getNetwork(this.getPayload());
          }
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          if (response.success) {
            this.networkRecords = response.data.data;
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.networkRecords = [];
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
    this.getNetworks();
  }

  getNetworks(): void {
    this.searchSubject.next(this.getPayload());
  }

  private getPayload(): NetworkPayload {
    return {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      query: this.search,
      searchType: this.networkType,
      orderType: this.selectedSort.code,
    };
  }

  assignAdvisor(userId: string): void {
    //console.log('Assigning advisor to user:', userId);
  }

  remove(userId: string): void {
    //console.log('Removing user:', userId);
  }

  onSearch(): void {
    this.getNetworks();
  }

  toggleNetworkType(type: NetworkViewType): void {
    this.isLoading = true;
    this.currentPage = 1;
    this.search = '';
    this.networkType = type;
    this.searchSubject.next(this.getPayload());
    this.getNetworks();
  }

  onSort(event: any): void {
    this.selectedSort = event.value;
    this.searchSubject.next(this.getPayload());
    this.getNetworks();
  }

  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.search = input;
    this.searchSubject.next(this.getPayload());
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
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

  // Helper method to check active state for Premium users
  isPremiumActive(): boolean {
    return this.networkType === SubscriptionType.Premium;
  }

  // Helper method to check active state for Freemium users
  isFreemiumActive(): boolean {
    return this.networkType === SubscriptionType.Freemium;
  }
}