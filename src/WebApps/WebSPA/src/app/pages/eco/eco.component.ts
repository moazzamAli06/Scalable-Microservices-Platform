import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { EcoSearchType } from '@lib/enums/indext';
import { SortingType } from '@lib/enums/network.enum';
import { Category, Company, CompanyFilter, Industry } from '@lib/interfaces';
import { InvestmentPreferencePipe, InvestmentSizePipe, InvestmentStagePipe } from '@lib/pipes/associated-user-type.pipe';
import { CategoryService } from '@lib/services/category/category.service';
import { CompanyService } from '@lib/services/company/company.service';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { common } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { HeaderComponent } from '@pages/auth/header/header.component';
import { FilterComponent } from '@pages/ecosystem/filter/filter.component';
import { DropdownModule } from 'primeng/dropdown';
import { debounceTime, distinctUntilChanged, forkJoin, of, Subject, switchMap, takeUntil } from 'rxjs';

@Component({
  selector: 'app-eco',
  standalone: true,
  imports: [
    FilterComponent,
    HeaderComponent,
    TranslateModule,
    CommonModule,
    SkeletonLoaderComponent,
    CardComponent,
    DropdownModule,
    FormsModule,
    PaginationComponent,
    InvestmentPreferencePipe,
    InvestmentSizePipe,
    InvestmentStagePipe,
    RouterModule,
    CompanyCardComponent,
  ],
  templateUrl: './eco.component.html',
  styleUrl: './eco.component.css',
})
export class EcoComponent implements OnInit, OnDestroy {
  // === SORTING OPTIONS ===
  sortingOptions = [
    { name: this.translate.instant('common.ascending'), code: SortingType.AlphabeticAsc },
    { name: this.translate.instant('common.descending'), code: SortingType.AlphabeticDesc },
    { name: this.translate.instant('common.recent'), code: SortingType.RecentlyAdded },
  ];

  selectedSort = this.sortingOptions[0];
  searchType = EcoSearchType;
  selectedSearchType = EcoSearchType.EcoSystem;

  // === STATE ===
  isLoading = true;
  search = '';
  currentPage = 1;
  itemsPerPage = 10;
  totalItems = 0;
  totalPages = 1;

  companies: Company[] = [];
  industries: Industry[] = [];
  categories: Category[] = [];
  commonUtils = common;

  // === FILTER OBJECT ===
  filter: CompanyFilter = {
    categoryIds: [],
    userId: '',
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

  // === RXJS SUBJECTS ===
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<CompanyFilter>();

  constructor(
    private _companyService: CompanyService,
    private _categoryService: CategoryService,
    private _errorHandler: ErrorHandlerService,
    private router: Router, // Injected for navigation
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    this.setupSearchPipeline();
    this.getIndustriesCategoriesAndCompanies();
  }

  // === SEARCH PIPELINE ===
  private setupSearchPipeline(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged((prev, curr) =>
          JSON.stringify(prev) === JSON.stringify(curr)
        ),
        switchMap((query) => {
          this.isLoading = true;
          this.filter = { ...this.filter, ...query };
          return this._companyService.filterCompanies(this.filter);
        }),
        takeUntil(this.destroy$)
      )
      .subscribe({
        next: (response) => {
          if (response) {
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.companies = response.data.map((item: Company) => ({
              ...item,
            }));
          }
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this.companies = [];
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.genericError'),
          });
        },
      });
  }

  // === INITIAL DATA LOAD ===
  getIndustriesCategoriesAndCompanies(): void {
    this.isLoading = true;

    forkJoin({
      industries: this._companyService.getIndustries(),
      categories: this._categoryService.getCategories(),
    })
      .pipe(
        takeUntil(this.destroy$),
        switchMap(({ industries, categories }) => {
          this.industries = industries.data.sort((a, b) =>
            a.title.localeCompare(b.title)
          );
          this.categories = categories.data.sort((a, b) =>
            a.name.localeCompare(b.name)
          );

          return this.companies.length < 1
            ? this._companyService.filterCompanies(this.filter)
            : of({
                data: this.companies,
                totalRecords: this.totalItems,
                pageNumber: this.currentPage,
              });
        })
      )
      .subscribe({
        next: (response) => {
          if (response) {
            this.companies = response.data.map((item: Company) => ({
              ...item,
            }));
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: (err) => {
          this.isLoading = false;
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.genericError'),
          });
        },
      });
  }

  // === SEARCH HANDLERS ===
  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.search = input;
    this.filter.searchQuery = input;
    this.currentPage = 1;
    this.filter.pageNumber = 1;
    this.getCompanies();
  }

  onSearch(): void {
    this.filter.searchQuery = this.search;
    this.currentPage = 1;
    this.filter.pageNumber = 1;
    this.getCompanies();
  }

  private getCompanies(): void {
    this.searchSubject.next(this.filter);
  }

  // === FILTER CHANGE ===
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

  // === SEARCH TYPE TOGGLE ===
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

  // === SORTING ===
  onSort(event: any): void {
    this.selectedSort = event.value;
    this.filter.sortBy = event.value.code;
    this.getCompanies();
  }

  // === PAGINATION ===
  onPageChange(page: number): void {
    this.currentPage = page;
    this.filter.pageNumber = page;
    this.getCompanies();
  }

  // === COMPANY ACTION HANDLERS (Join, Claim, View, Name Click) ===
  navigateToSignup(company: Company): void {
    this.router.navigate(['/auth/signup'], {
      queryParams: { plan: 'entrepreneur-free' },
    });
  }

  claimCompanyEvent(company: Company): void {
    //console.log('Claim company event:', company);
    this.navigateToSignup(company);
  }

  joinCompanyEvent(company: Company): void {
    //console.log('Join company event:', company);
    this.navigateToSignup(company);
  }

  // === CLEANUP ===
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}