import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FiltersComponent } from '@lib/components/shared/filters/filters.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { SearchType, SortingType } from '@lib/enums/network.enum';
import { UserRole } from '@lib/enums/user-role.enum';
import { ConnectedUser, Filter, InvitePayload, NetworkItem, NetworkPayload } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

@Component({
  selector: 'app-network',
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
  templateUrl: './network.component.html',
})
export class NetworkComponent implements OnDestroy, OnInit {
  sortingOptions = [
    { name: this.translate.instant('common.ascending'), code: SortingType.AlphabeticAsc },
    { name: this.translate.instant('common.descending'), code: SortingType.AlphabeticDesc },
    { name: this.translate.instant('common.recent'), code: SortingType.RecentlyAdded },
  ];
  isLoading = true;
  searchType = SearchType;
  selectedFilters: Filter[] = [];
  filters = [
    // { title: 'Type', options: ['Founder', 'Investor', 'Employee', 'Advisor', 'Business Partner'] },
    { title: this.translate.instant('common.position'), showInput: true, options: ['CEO', 'CTO', 'Developer'] },
    // { title: 'Location', options: ['New York', 'San Francisco', 'Remote'] },
  ];
  selectedSort = this.sortingOptions[0];
  networkType = SearchType.Community;
  search = '';
  btnLoadingState: Record<string, boolean> = {}; // Track loading by user ID
  networkRecords: NetworkItem[] | ConnectedUser[] = [];
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0; // For example, set the total items count from an API
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userRoles = UserRole;
  userRole = storage.getUserRole();
  commonUtils = common;
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<NetworkPayload>();

  constructor(
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _messagingService: MessagingService,
    private translate: TranslateService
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
            this.isLoading = false;
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.networkRecords = [];
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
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

  sendInvite(userId: string): void {
    this.btnLoadingState[userId] = true;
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.inviteSuccess') });
            this.networkRecords.map(u => {
              if (userId === u.id) {
                u.status = 2;
              }
            });
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.inviteError') });
        },
      });
  }

  accept(userId: string): void {
    this.btnLoadingState[userId] = true;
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.acceptSuccess') });
            this.getNetworks();
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.acceptError') });
        },
      });
  }

  reject(userId: string): void {
    this.btnLoadingState[userId] = true;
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.rejectSuccess') });
            this.networkRecords.map(u => {
              if (userId === u.id) {
                u.status = 0;
              }
            });
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.rejectError') });
        },
      });
  }

  openChat(user: ConnectedUser): void {
    this._messagingService.setActiveUser(user);
  }

  onSearch(): void {
    this.getNetworks();
  }

  toggleNetworkType(type: number): void {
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
  goToCommunityTab(): void {
  this.toggleNetworkType(this.searchType.Community);
}

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
