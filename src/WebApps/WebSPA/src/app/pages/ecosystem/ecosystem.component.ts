import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { EcoSearchType } from '@lib/enums/eco.enum';
import { SortingType } from '@lib/enums/network.enum';
import { Category, claimStatus, Company, CompanyFilter, Industry } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { CategoryService, ClaimService, CompanyService, ErrorHandlerService, JoinRequestService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, forkJoin, Subject, switchMap, takeUntil } from 'rxjs';
import { FilterComponent } from './filter/filter.component';

@Component({
  selector: 'app-ecosystem',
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
    CompanyCardComponent,
    
  ],
  templateUrl: './ecosystem.component.html',
  styleUrl: './ecosystem.component.css',
})
export class EcosystemComponent implements OnInit, OnDestroy {
  /* ==============================================================
   *  SELECT OPTIONS & ENUMS
   * ============================================================== */
  sortingOptions = [
    { name: this.translate.instant('common.ascending'), code: SortingType.AlphabeticAsc },
    { name: this.translate.instant('common.descending'), code: SortingType.AlphabeticDesc },
    { name: this.translate.instant('common.recent'), code: SortingType.RecentlyAdded },
  ];
  selectedSort = this.sortingOptions[0];

  searchType = EcoSearchType;
  selectedSearchType = EcoSearchType.EcoSystem;

  /* ==============================================================
   *  STATE
   * ============================================================== */
  currentUserId: string = storage.getUserId();
  companies: Company[] = [];
  industries: Industry[] = [];
  categories: Category[] = [];

  isLoading = true;
  search = '';
  currentPage = 1;
  itemsPerPage = 10;
  totalItems = 0;
  totalPages = 1;

  companyIdToLeave: string | null = null;
  showDeclineJoinRequestConfirmDialog = false;
  showDeleteAlert = false;
  companyIdToDelete: string | null = null;
  claimLoading: Map<string, boolean> = new Map();
  joinLoading: Map<string, boolean> = new Map();

  commonUtils = common;

  /* ==============================================================
   *  FILTER OBJECT
   * ============================================================== */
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

  /* ==============================================================
   *  RXJS
   * ============================================================== */
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<CompanyFilter>();

  constructor(
    private router: Router,
    private _claimService: ClaimService,
    private _companyService: CompanyService,
    private _categoryService: CategoryService,
    private _joinRequestService: JoinRequestService,
    private _errorHandler: ErrorHandlerService,
    private translate: TranslateService
  ) {}

  /* ==============================================================
   *  LIFECYCLE
   * ============================================================== */
  ngOnInit(): void {
    this.setupSearchDebounce();
    this.getIndustriesCategoriesAndCompanies();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /* ==============================================================
   *  SEARCH DEBOUNCE
   * ============================================================== */
  private setupSearchDebounce(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((query) => {
          this.isLoading = true;
          this.filter = { ...this.filter, ...query };
          return this._companyService.filterCompanies(this.filter);
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: (response) => {
          if (response) {
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.companies = response.data;
          }
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.companies = [];
          this._errorHandler.showMessage({ severity: 'error', summary: 'Error', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  /* ==============================================================
   *  DATA FETCHING
   * ============================================================== */
  private getIndustriesCategoriesAndCompanies(): void {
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
          return this._companyService.filterCompanies(this.filter);
        }),
      )
      .subscribe({
        next: (response) => {
          if (response) {
            this.companies = response.data;
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: 'Error', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  private getCompanies(): void {
    this.searchSubject.next(this.filter);
  }

  /* ==============================================================
   *  FILTER / SORT / PAGINATION
   * ============================================================== */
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

  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.search = input;
    this.filter.searchQuery = input;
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

  /* ==============================================================
   *  FAVORITE
   * ============================================================== */
  favourite(companyId: string): void {
    const userId = storage.getUserId();
    const company = this.companies.find((c) => c.id === companyId);
    if (!company) return;

    const newStatus = !company.isFavourite;
    this._companyService.favouriteCompany(companyId, userId, newStatus).subscribe({
      next: () => {
        this.companies = this.companies.map((c) =>
          c.id === companyId ? { ...c, isFavourite: newStatus } : c,
        );
      },
      error: (err) => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.favouriteError'),
        });
      },
    });
  }

  navigateToCompanyDetails(companyId: string): void {
    // Implement navigation as per your routing strategy
    this.router.navigate([`/ecosystem/company/${companyId}`]);
  }

  /* ==============================================================
   *  CLAIM / JOIN (called from CompanyCard)
   * ============================================================== */
  claimCompanyEvent(company: Company): void {
    this.claimCompanyInternal(company.id);
  }

  joinCompanyEvent(company: Company): void {
    this.joinCompany(company.id);
  }

  private claimCompanyInternal(companyId: string): void {
    this.claimLoading.set(companyId, true);
    this._companyService.claimCompany(companyId).subscribe({
      next: (response) => {
        if (response.success) {
          this.companies = this.companies.map((c) =>
            c.id === companyId ? { ...c, isCompanyAlreadyClaimedByUser: true } : c,
          );
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('ecosystem.claimSuccess'),
          });
        } else {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.claimError'),
          });
        }
        this.claimLoading.set(companyId, false);
      },
      error: () => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.claimCompanyError'),
        });
        this.claimLoading.set(companyId, false);
      },
    });
  }

  private joinCompany(companyId: string): void {
    this.joinLoading.set(companyId, true);
    const userId = storage.getUserId();
    this._companyService.joinRequestCompany(companyId, userId).subscribe({
      next: (response) => {
        if (response.success) {
          this.companies = this.companies.map((c) =>
            c.id === companyId ? { ...c, isUserAssociated: false, isPendingJoinRequestByUser: true } : c,
          );
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('ecosystem.companyJoinSuccess'),
          });
        } else {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.companyJoinError'),
          });
        }
        this.joinLoading.set(companyId, false);
      },
      error: () => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.companyJoinError'),
        });
        this.joinLoading.set(companyId, false);
      },
    });
  }

  /* ==============================================================
   *  ADD BUTTON (top-right in ecosystem)
   * ============================================================== */
  onAddCompany(): void {
    // Implement navigation or modal as per your routing strategy
    // Example: this.router.navigate(['/settings/add-business']);
    //console.log('Add company button clicked – implement navigation here');
  }

  /* ==============================================================
   *  DELETE COMPANY (optional – keep if needed)
   * ============================================================== */
  openDeleteConfirmation(companyId: string): void {
    this.companyIdToDelete = companyId;
    this.showDeleteAlert = true;
  }

  confirmDelete(): void {
    if (this.companyIdToDelete) {
      this.removeCompany(this.companyIdToDelete);
      this.showDeleteAlert = false;
      this.companyIdToDelete = null;
    }
  }

  cancelDelete(): void {
    this.showDeleteAlert = false;
    this.companyIdToDelete = null;
  }
  declineCompanyClaim(companyId: string): void {
      const company = this.companies.find(item => item.id === companyId);
      if (company) {
        this._claimService.updateClaimStatus(companyId, storage.getUserId(), claimStatus.REJECTED).subscribe({
          next: (response: ApiResponse<boolean>) => {
            if (response.data) {
              if (this.companies) {
                this.companies = this.companies.map((c: any) =>
              c.id === companyId
                ? {
                    ...c,
                    isCompanyAlreadyClaimedByUser: false 
                  }
                : c
            );
                this._errorHandler.showMessage({
                  severity: 'success',
                  summary: 'Success',
                  detail: this.translate.instant('ecosystem.claimRequestDeclineSuccess'),
                });
              }
            }
          },
          error: err => {
            this._errorHandler.showMessage({
              severity: 'error',
              summary: 'Error',
              detail: this.translate.instant('ecosystem.failedToLeave'),
            });
          },
        });
      }
    }
  handleDeclineClaimConfirm(): void {
    if (this.companyIdToLeave) {
      this.declineCompanyClaim(this.companyIdToLeave);
    }
    this.companyIdToLeave = null;
  }
  handleDeclineJoinRequestConfirm(): void {
    this.showDeclineJoinRequestConfirmDialog = false;
     if (this.companyIdToLeave) {
      this.declineCompanyJoinRequest(this.companyIdToLeave);
    }
    this.companyIdToLeave = null;
  }
  declineCompanyJoinRequest(companyId: string): void {
    const company = this.companies.find(item => item.id === companyId);
      if (company) {
        this._joinRequestService.updateJoinRequestStatus(companyId, storage.getUserId(), claimStatus.REJECTED).subscribe({
          next: (response: ApiResponse<boolean>) => {
            if (response.success) {
          this.companies = this.companies.map((c) =>
            c.id === companyId ? { ...c, isUserAssociated: false, isPendingJoinRequestByUser: false } : c,
          );
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('ecosystem.companyJoinRequestDeclineSuccess'),
          });
        } else {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.companyJoinError'),
          });
        }
          },
          error: err => {
            this._errorHandler.showMessage({
              severity: 'error',
              summary: 'Error',
              detail: this.translate.instant('ecosystem.failedToLeave'),
            });
          },
        });
      }
  }
  private removeCompany(companyId: string): void {
    this._companyService.RemoveCompany(companyId).subscribe({
      next: () => {
        this.companies = this.companies.filter((c) => c.id !== companyId);
        this.totalItems -= 1;
        this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
        this._errorHandler.showMessage({
          severity: 'success',
          summary: 'Success',
          detail: this.translate.instant('ecosystem.companyDeletedSuccess'),
        });
      },
      error: () => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.companyDeletedError'),
        });
      },
    });
  }
}