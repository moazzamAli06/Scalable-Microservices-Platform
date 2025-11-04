import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { EcoSearchType } from '@lib/enums/eco.enum';
import { SortingType } from '@lib/enums/network.enum';
import { Category, Company, CompanyFilter, Industry } from '@lib/interfaces';
import {
  InvestmentPreferencePipe,
  InvestmentSizePipe,
  InvestmentStagePipe,
} from '@lib/pipes/associated-user-type.pipe';
import { CategoryService, CompanyService, ErrorHandlerService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, forkJoin, of, Subject, switchMap, takeUntil } from 'rxjs';
import { FilterComponent } from './filter/filter.component';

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
    FilterComponent,
    InvestmentPreferencePipe,
    InvestmentSizePipe,
    InvestmentStagePipe,
    ConfirmDialogComponent,
  ],
  templateUrl: './ecosystem.component.html',
  styleUrl: './ecosystem.component.css',
})
export class EcosystemComponent implements OnDestroy, OnInit {
  sortingOptions = [
    { name: 'Ascending', code: SortingType.AlphabeticAsc },
    { name: 'Descending', code: SortingType.AlphabeticDesc },
    { name: 'Recent', code: SortingType.RecentlyAdded },
  ];
  currentUserId: string;
  companies: Company[] = [];
  industries: Industry[] = [];
  categories: Category[] = [];
  isLoading = true;
  selectedSort = this.sortingOptions[0];
  searchType = EcoSearchType;
  selectedSearchType = EcoSearchType.EcoSystem;
  search = '';
  currentPage = 1;
  itemsPerPage = 10;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  userRole = storage.getUserRole();
  commonUtils = common;
  showDeleteAlert = false;
  companyIdToDelete: string | null = null;

  filter: CompanyFilter = {
    categoryIds: [],
    userId: storage.getUserId() || '',
    industryIds: [],
    investmentStage: null,
    investmentSize: null,
    investmentPreference: null,
    searchQuery: null,
    pageNumber: this.currentPage,
    pageSize: this.itemsPerPage,
    sortBy: SortingType.AlphabeticAsc,
    onlyFavourites: false,
  };

  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<CompanyFilter>();

  constructor(
    private _companyService: CompanyService,
    private _categoryService: CategoryService,
    private _errorHandler: ErrorHandlerService,
  ) {
    this.currentUserId = storage.getUserId();
  }

  ngOnInit(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(query => {
          this.isLoading = true;
          this.filter = { ...this.filter, ...query };
          return this._companyService.filterCompanies(this.filter);
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          if (response) {
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.companies = response.data.map((item: Company) => ({
              ...item,
              // isFavorite: item.isFavorite ?? false,
              // isPendingApproval: item.isPendingApproval ?? false
            }));
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.companies = [];
          this._errorHandler.showMessage({ severity: 'error', summary: 'Error', detail: err.message });
        },
      });

    this.getIndustriesCategoriesAndCompanies();
  }

  onFilterChange(filter: CompanyFilter): void {
    this.filter = {
      ...this.filter,
      categoryIds: filter.categoryIds,
      industryIds: filter.industryIds,
      investmentStage: filter.investmentStage,
      investmentSize: filter.investmentSize,
      investmentPreference: filter.investmentPreference,
      pageNumber: 1,
      searchQuery: this.search,
    };
    this.currentPage = 1;
    this.getCompanies();
  }

  getIndustriesCategoriesAndCompanies(): void {
    this.isLoading = true;
    forkJoin({
      industries: this._companyService.getIndustries(),
      categories: this._categoryService.getCategories(),
    })
      .pipe(
        takeUntil(this.destroy$),
        switchMap(({ industries, categories }) => {
          this.industries = industries.data.sort((a, b) => a.title.localeCompare(b.title));
          this.categories = categories.data.sort((a, b) => a.name.localeCompare(b.name));
          return this.companies.length < 1
            ? this._companyService.filterCompanies(this.filter)
            : of({ data: this.companies, totalRecords: this.totalItems, pageNumber: this.currentPage });
        }),
      )
      .subscribe({
        next: response => {
          if (response) {
            this.companies = response.data.map((item: Company) => ({
              ...item,
              // isFavorite: item.isFavorite ?? false,
              // isPendingApproval: item.isPendingApproval ?? false
            }));
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: 'Error', detail: err.message });
        },
      });
  }

  getCompanies(): void {
    this.searchSubject.next(this.filter);
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.filter.pageNumber = page;
    this.getCompanies();
  }

  onSearch(): void {
    this.filter.searchQuery = this.search;
    this.currentPage = 1;
    this.filter.pageNumber = 1;
    this.getCompanies();
  }

  toggleSearchType(type: EcoSearchType): void {
    this.isLoading = true;
    this.currentPage = 1;
    this.search = '';
    this.selectedSearchType = type;
    this.filter = {
      ...this.filter,
      onlyFavourites: type === EcoSearchType.Favorites,
      pageNumber: 1,
      searchQuery: '',
    };
    this.getCompanies();
  }

  onSort(event: any): void {
    this.selectedSort = event.value;
    this.filter.sortBy = event.value.code;
    this.getCompanies();
  }

  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.search = input;
    this.filter.searchQuery = input;
    this.currentPage = 1;
    this.filter.pageNumber = 1;
    this.getCompanies();
  }

  favourite(companyId: string): void {
    const userId = storage.getUserId();
    const company = this.companies.find(item => item.id === companyId);
    if (company) {
      const newFavoriteStatus = !company.isFavourite;
      this._companyService.favouriteCompany(companyId, userId, newFavoriteStatus).subscribe({
        next: () => {
          this.companies = this.companies.map((item: Company) => {
            if (item.id === companyId) {
              return { ...item, isFavourite: newFavoriteStatus };
            }
            return item;
          });
        },
        error: err => {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to update favorite status',
          });
        },
      });
    }
  }

  JoinCompany(companyId: string): void {
  const userId = storage.getUserId();
  const company = this.companies.find(item => item.id === companyId);
  if (company) {
    this._companyService.joinRequestCompany(companyId, userId).subscribe({
      next: () => {
        this.companies = this.companies.map((item: Company) => {
          if (item.id === companyId) {
            return { ...item, isUserAssociated: true };
          }
          return item;
        });
        this._errorHandler.showMessage({
          severity: 'success',
          summary: 'Success',
          detail: 'Successfully joined the company',
        });
      },
      error: err => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to join company',
        });
      },
    });
  }
}

 claimCompany(companyId: string): void {
  const company = this.companies.find(item => item.id === companyId);
  if (company) {
    this._companyService.claimCompany(companyId).subscribe({
      next: (response) => {
        if (response.success) {
          this.companies = this.companies.map((item: Company) => {
            if (item.id === companyId) {
              return { ...item, isCompanyAlreadyClaimedByUser: true };
            }
            return item;
          });
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: response.message || 'Company claim request submitted successfully',
          });
        } else {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: response.message || 'Failed to submit claim request',
          });
        }
      },
      error: err => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to submit company claim request',
        });
      },
    });
  }
}

  openDeleteConfirmation(companyId: string): void {
    this.companyIdToDelete = companyId;
    this.showDeleteAlert = true;
  }

  confirmDelete(): void {
    if (this.companyIdToDelete) {
      this.RemoveCompany(this.companyIdToDelete);
      this.showDeleteAlert = false;
      this.companyIdToDelete = null;
    }
  }

  cancelDelete(): void {
    this.showDeleteAlert = false;
    this.companyIdToDelete = null;
  }

 RemoveCompany(companyId: string): void {
  const company = this.companies.find(item => item.id === companyId);
  if (company) {
    this._companyService.RemoveCompany(companyId).subscribe({
      next: () => {
        this.companies = this.companies.filter((item: Company) => item.id !== companyId);
        this.totalItems -= 1;
        this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
        this._errorHandler.showMessage({
          severity: 'success',
          summary: 'Success',
          detail: 'Successfully deleted the company',
        });
      },
      error: err => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: 'Failed to delete company',
        });
      },
    });
  }
}

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
