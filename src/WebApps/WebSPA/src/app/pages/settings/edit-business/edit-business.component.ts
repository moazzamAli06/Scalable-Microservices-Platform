/* eslint-disable indent */
/* eslint-disable @typescript-eslint/no-explicit-any */
import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { SearchBarComponent } from '@lib/components/shared/search-bar/search-bar.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { countries } from '@lib/constants';
import { CanDeactivateGuard } from '@lib/guards';
import { Category, Company, CompanyCategory, CompanyIndustry, Industry, Service } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { CategoryService, CompanyService, ErrorHandlerService, UserService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';
import { InputSwitchModule } from 'primeng/inputswitch';
import { catchError, debounceTime, distinctUntilChanged, forkJoin, of, Subject, switchMap, takeUntil } from 'rxjs';

// URL Validator without modifying input field
export const formValidations = {
  strictEmailValidator: Validators.email, // Assuming this is defined elsewhere
  urlValidator(): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      const value = control.value;

      // Allow empty URLs (optional field)
      if (!value) {
        return null;
      }

      // Trim the input
      const inputValue = value.trim();

      // Regular expression to validate URLs (with or without protocol, supports complex paths)
      const urlPattern = /^((https?:\/\/)?(www\.)?[\da-z.-]+\.[a-z]{2,6}(\/[\w\d\-._~:/?#[\]@!$&'()*+,;=]*)?)$/i;

      // Check if the input or normalized URL is valid
      const normalizedUrl = inputValue.match(/^https?:\/\//i) ? inputValue : `https://${inputValue}`;
      if (!urlPattern.test(inputValue) && !urlPattern.test(normalizedUrl)) {
        return { invalidUrl: { value: control.value } };
      }

      // Do not update the form control's value (keep user's input as-is)
      return null;
    };
  },
};

// Enum values as objects for display
const INVESTMENT_STAGES = [
  { value: 1, label: 'profile.businessForm.earlyStage' },
  { value: 2, label: 'profile.businessForm.lateStage' },
  { value: 3, label: 'profile.businessForm.turnaround' }
];
const INVESTMENT_SIZES = [
  { value: 1, label: 'profile.businessForm.upTo250k' },
  { value: 2, label: 'profile.businessForm.upTo1M' },
  { value: 3, label: 'profile.businessForm.above1M' }
];
const INVESTMENT_PREFERENCES = [
  { value: 1, label: 'profile.businessForm.ventureCapitalCases' },
  { value: 2, label: 'profile.businessForm.traditionalCases' }
];

@Component({
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MultiSelectModule,
    TranslateModule,
    CardComponent,
    ReactiveFormsModule,
    ButtonComponent,
    InputComponent,
    DropdownModule,
    InputSwitchModule,
    ImgCropperComponent,
    FloatLabelModule,
    ConfirmDialogComponent,
    SearchBarComponent,
    SkeletonLoaderComponent
  ],
  templateUrl: './edit-business.component.html',
})
export class EditBusinessComponent implements OnInit, OnDestroy, CanDeactivateGuard {
  businessForm: FormGroup;
  companyId!: string;
  holdingCompanyId!: string;
  submitBtnTxt: string = this.translate.instant('profile.businessForm.save');
  cvr: string = '';
  isCvrTxtDisable: boolean = false;
  disabled: boolean = false;
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();
  search = '';
  isSubmitBtnVisible = true;
  isLoading = false;
  isLoaded = false;
  file: File | null = null;
  isCvrInvalid = false;
  showServices = false;
  isCropperVisible = false;
  imageChangedEvent: any = null;
  companyProfileImage: any = null;
  tempCompanyImage: any = null;
  base64Image: string | null = null;
  selectedIndustries: string[] = [];
  selectedCategories: string[] = [];
  selectedServices: any[] = [];
  countries: { name: string; code: string }[] = countries;
  industries: Industry[] = [];
  categories: Category[] = [];
  services: { label: string; items: Service[] }[] = [];
  investmentStages = INVESTMENT_STAGES;
  investmentSizes = INVESTMENT_SIZES;
  investmentPreferences = INVESTMENT_PREFERENCES;

  // Unsaved changes tracking
  isFormDirty = false;
  showUnsavedChangesDialog = false;
  pendingNavigation: any = null;

  // Company status properties for template binding
  isCompanyAlreadyExist = false;
  isCompanyAlreadyClaimedByUser = false;
  isAssociated = false;
  isAdmin = false;
  isCompanyOpenToClaim = false;
  // Indicates whether the loaded company already has a CVR number stored
  hasExistingCvr = false;

  constructor(
    private route: ActivatedRoute,
    private _fb: FormBuilder,
    private _companyService: CompanyService,
    private _categoryService: CategoryService,
    private _errorHandler: ErrorHandlerService,
    private _userService: UserService,
    private router: Router,
    private translate: TranslateService
  ) {
    this.businessForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      email: ['', [Validators.email, Validators.maxLength(100)]],
      phoneNumber: ['', [Validators.maxLength(13)]],
      cvrNumber: ['', [Validators.required, Validators.maxLength(8), Validators.minLength(8)]],
      // Frontend flag: true = CVR-based onboarding, false = manual registration
      isCvrBasedRegistration: [true],
      address: ['', [Validators.maxLength(200)]],
      zipcode: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(20)]],
      country: ['', Validators.required],
      industry: [[]],
      category: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
      description: ['', Validators.maxLength(500)],
      isCompanyAlreadyExist: [false],
      investmentStage: [''],
      investmentSize: [''],
      investmentPreference: [''],
    });
  }

  ngOnInit(): void {
    this.isLoaded = false;
    this.updateInvestmentOptionLabels();
    this.translate.onLangChange
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.updateInvestmentOptionLabels());
    this.initializeComponent();
    this.setupSearchPipeline();
    this.setupFormChangeTracking();

    // Toggle CVR validators based on flag
    this.businessForm.get('isCvrBasedRegistration')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe((useCvr: boolean) => {
        const cvrControl = this.businessForm.get('cvrNumber');
        if (!cvrControl) return;
        if (useCvr) {
          cvrControl.setValidators([Validators.required, Validators.maxLength(8), Validators.minLength(8)]);
        } else {
          cvrControl.clearValidators();
        }
        cvrControl.updateValueAndValidity({ emitEvent: false });
      });
  }

  getUser(): void {
    this._userService.getUserProfileInfo(storage.getUserId()).subscribe({
      next: response => {
        if (response.success) {
          if (response.data?.holdingCompanyId) this.holdingCompanyId = response.data?.holdingCompanyId;
        }
      },
      error: err => {
        console.error('Error fetching user profile:', err);
      },
    });
  }

  getIndustriesCategoriesAndCompany(): void {
    this.isLoaded = false;
    forkJoin({
      industries: this._companyService.getIndustries(),
      categories: this._categoryService.getCategories()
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
          return this.companyId
            ? this._companyService.getCompany(this.companyId, storage.getUserId())
            : of(null);
        })
      )
      .subscribe({
        next: response => {
          if (response && response.data) {
            const patchData: any = {
              name: response.data.name && response.data.name.trim() ? response.data.name : this.businessForm.get('name')?.value,
              email: response.data.email || '',
              phoneNumber: response.data.phoneNumber || '',
              cvrNumber: response.data.cvrNumber || this.businessForm.get('cvrNumber')?.value,
              address: response.data.address || '',
              zipcode: response.data.zipcode || '',
              city: response.data.city || '',
              country: countries.find(x => x.code === response.data.country) ?? null,
              websiteUrl: response.data.websiteUrl || '',
              description: response.data.description || '',
              isCvrBasedRegistration: response.data.isCvrBasedRegistration ?? true,
              investmentStage: response.data.investmentStage || '',
              investmentSize: response.data.investmentSize || '',
              investmentPreference: response.data.investmentPreference || '',
              industry: response.data.companyIndustries ? response.data.companyIndustries.map((ci: CompanyIndustry) => this.industries.find(i => i.id === ci.industryId)) : [],
              category: response.data.companyCategories ? response.data.companyCategories.map((cc: CompanyCategory) => this.categories.find(c => c.id === cc.categoryId)) : [],
            };
            this.businessForm.patchValue(patchData, { emitEvent: false });
            // Determine CVR behavior on edit:
            // If a CVR number already exists, lock the flag and CVR field.
            // If no CVR is present, allow user to toggle flag and add CVR.
            this.hasExistingCvr = !!(response.data.cvrNumber && response.data.cvrNumber.trim().length > 0);
            const cvrControl = this.businessForm.get('cvrNumber');
            const cvrFlagControl = this.businessForm.get('isCvrBasedRegistration');
            if (this.hasExistingCvr) {
              cvrControl?.disable({ emitEvent: false });
              cvrFlagControl?.setValue(true, { emitEvent: false });
              cvrFlagControl?.disable({ emitEvent: false });
            } else {
              cvrControl?.enable({ emitEvent: false });
              cvrFlagControl?.enable({ emitEvent: false });
            }
            if (response.data.companyIndustries) this.setSelectedCompanyIndustries(response.data.companyIndustries);
            if (response.data.companyCategories) this.setSelectedCompanyCategories(response.data.companyCategories);
            this.companyProfileImage = response.data.imageUrl;
            this.cvr = response.data.cvrNumber || this.cvr;

            // Update company status properties for template binding
            this.isCompanyAlreadyExist = response.data.isCompanyAlreadyExist || false;
            this.isCompanyAlreadyClaimedByUser = response.data.isCompanyAlreadyClaimedByUser || false;
            this.isAssociated = response.data.isAssociated || false;
            this.isAdmin = response.data.isAdmin || false;
            this.isCompanyOpenToClaim = response.data.isCompanyOpenToClaim || false;
            this.updateSubmitButtonText(response.data);
          }
        },
        error: err => {
          console.error('Error fetching industries/categories/company:', err);
          this.isLoaded = true;
        },
        complete: () => {
          this.isLoaded = true;
        }
      });
  }

  onSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    // Normalize websiteUrl before submission
    const formData = {
      ...this.businessForm.getRawValue(),
      id: this.companyId,
      name: this.businessForm.getRawValue().name ? this.businessForm.getRawValue().name.trim() : '',
      address: this.businessForm.getRawValue().address ? this.businessForm.getRawValue().address.trim() : '',
      city: this.businessForm.getRawValue().city ? this.businessForm.getRawValue().city.trim() : '',
      companyType: 1,
      country: this.businessForm.getRawValue().country?.code || '',
      imageUrl: this.companyProfileImage,
      userId: storage.getUserId(),
      companyIndustries: this.getSelectedCompanyIndustries(),
      companyCategories: this.getSelectedCompanyCategories(),
      investmentStage: this.businessForm.getRawValue().investmentStage ? this.businessForm.getRawValue().investmentStage : null,
      investmentSize: this.businessForm.getRawValue().investmentSize ? this.businessForm.getRawValue().investmentSize : null,
      investmentPreference: this.businessForm.getRawValue().investmentPreference ? this.businessForm.getRawValue().investmentPreference : null,
      websiteUrl: this.businessForm.getRawValue().websiteUrl && !this.businessForm.getRawValue().websiteUrl.match(/^https?:\/\//i)
        ? `https://${this.businessForm.getRawValue().websiteUrl}`
        : this.businessForm.getRawValue().websiteUrl,
    };
    if (this.file && this.companyId && this.companyId !== "00000000-0000-0000-0000-000000000000") {
      formData.append('image', this.file, this.file?.name);
    }
    const successHandler = (response: any) => {
      if (response.success) {
        if (response?.data?.companyIndustries) this.setSelectedCompanyIndustries(response?.data?.companyIndustries);
        if (response?.data?.companyCategories) this.setSelectedCompanyCategories(response?.data?.companyCategories);
        this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.genericSuccess') });
        this.isFormDirty = false; // Reset form dirty state after successful save
        if (this.tempCompanyImage) {
          this.uploadImage(this.tempCompanyImage);
        } else {
          this.router.navigate(['/settings/account']);
        }
        this.isLoading = false;
      } else {
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
      }
    };

    if (this.companyId && this.companyId !== "00000000-0000-0000-0000-000000000000") {
      this._companyService
        .updateCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(successHandler);
    } else {
      this._companyService
        .createCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.companyId = response.data.id;
            successHandler(response);
          } else {
            this.isLoading = false;
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
          }
        });
    }
  }

  getSelectedCompanyIndustries(): any {
    if (this.selectedIndustries.length) {
      return this.selectedIndustries.map(industryId => {
        if (this.companyId) {
          return {
            industryId: industryId,
            companyId: this.companyId,
          };
        } else {
          return {
            industryId: industryId,
            companyId: null,
          };
        }
      });
    }
    return [];
  }

  getSelectedCompanyCategories(): any {
    if (this.selectedCategories.length) {
      return this.selectedCategories.map(categoryId => {
        if (this.companyId) {
          return {
            categoryId: categoryId,
            companyId: this.companyId,
          };
        } else {
          return {
            categoryId: categoryId,
            companyId: null,
          };
        }
      });
    }
    return [];
  }

  setSelectedCompanyCategories(companyCategories: CompanyCategory[]): void {
    if (!companyCategories.length) {
      return;
    }
    const selectedCategories = companyCategories.map(
      (category: any) => this.categories.find((x: Category) => x.id === category.categoryId),
    ).filter((category: any) => category);
    this.selectedCategories = selectedCategories.map((x: any) => x.id);
    this.businessForm.patchValue({
      category: selectedCategories,
    });
  }

  setSelectedCompanyIndustries(companyIndustries: CompanyIndustry[]): void {
    if (!companyIndustries.length) {
      return;
    }
    let selectedServices: any[] = [];
    const selectedIndustries = companyIndustries.map(
      (industry: any) => this.industries.find((x: Industry) => x.id === industry.industryId),
    ).filter((industry: any) => industry);
    this.services = selectedIndustries.map((x: any) => ({ items: x.services, label: x.title })).flat();
    this.selectedIndustries = selectedIndustries.map((x: any) => x.id);
    const selectedServicesId = companyIndustries.flatMap((industry: any) =>
      industry.companyServices ? industry.companyServices.map((service: any) => service.serviceId) : [],
    );
    selectedServices = selectedServicesId.map((serviceId: any) =>
      selectedIndustries.flatMap((x: any) => x.services).find((s: any) => s.id === serviceId),
    ).filter((service: any) => service);
    this.selectedServices = selectedServices;
    if (selectedIndustries.length > 0) {
      this.showServices = true;
    }
    this.businessForm.patchValue({
      industry: selectedIndustries,
    });
  }

  onChangeCategories(e: any): void {
    if (e.value.length) {
      this.selectedCategories = e.value.map((x: { id: string }) => x.id);
    }
  }

  onChangeIndustries(e: any): void {
    if (e.value.length) {
      this.services = e.value
        .map((x: { services: Service[]; title: string }) => ({ items: x.services, label: x.title }))
        .flat();
      this.selectedIndustries = e.value.map((x: { id: string }) => x.id);
      this.showServices = true;
    }
    if (!e.value.length) {
      this.showServices = !this.showServices;
    }
  }

  onChangeServices(e: any): void {
    if (e.value.length) {
      const industries = this.selectedIndustries.map((industryId: any) =>
        this.industries.find((x: any) => x.id === industryId),
      ).filter((industry: any) => industry);
      this.selectedServices = this.selectedServices.filter(service =>
        industries.some(industry => industry?.id === service.industryId),
      );
    }
  }

  openImageCropper(): void {
    this.isCropperVisible = true;
  }

  handleFileChangeEvent(event: any): void {
    this.imageChangedEvent = event;
    this.openImageCropper();
  }

  handleCroppedFile(file: File, base64Image: string): void {
    if (base64Image) {
      this.base64Image = base64Image;
    }
    if (file) {
      this.file = file;
      if (this.companyId && this.companyId !== "00000000-0000-0000-0000-000000000000") {
        this.uploadImage(file);
      } else {
        this.tempCompanyImage = file;
      }
    }
    this.isCropperVisible = false;
  }

  uploadImage(file: File): void {
    if (this.companyId && this.companyId !== "00000000-0000-0000-0000-000000000000") {
      this._companyService
        .updateProfileWithImage(this.companyId, file)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.companyProfileImage = response.data;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageUploadSuccess') });
            this.tempCompanyImage = null;
            this.isFormDirty = false; // Reset form dirty state after successful image upload
            this.router.navigate(['/settings/account']);
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageUploadError') });
          }
        });
    }
  }

  removeProfileImage(): void {
    if (this.companyProfileImage) {
      this._companyService
        .removeProfileImage(this.companyId)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.companyProfileImage = null;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageRemoveSuccess') });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageRemoveError') });
          }
        });
    } else {
      this.base64Image = null;
    }
  }

  onSearchInput(input: string): void {
    this.businessForm.get('cvrNumber')?.setValue(input, { emitEvent: false });
    this.cvr = input;
    this.searchSubject.next(input);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  @HostListener('window:beforeunload', ['$event'])
  beforeUnloadHandler(event: BeforeUnloadEvent): void {
    if (this.isFormDirty) {
      //this.showUnsavedChangesDialog = true;
      event.preventDefault();
      //event.returnValue = '';
    }
  }

  private initializeComponent(): void {
    this.companyId = this.route.snapshot.paramMap.get('id') ?? '';
    if (this.companyId) {
      this.businessForm.get('name')?.disable({ emitEvent: false });
    }
    this.getUser();
    this.getIndustriesCategoriesAndCompany();
  }

  private setupSearchPipeline(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap((input: string) => {
          this.search = input ?? '';
          if (this.search && this.search.length === 8 && /^\d{8}$/.test(this.search)) {
            return this._companyService.getCompanyByCvrNumber(this.search).pipe(
              catchError((err: any) => {
                if (err.status === 400) {
                  this.isCvrInvalid = true;
                }
                this.handleSearchError(err);
                return of(null); // Return null to continue the stream
              })
            );
          }
          return of(null);
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: (response: ApiResponse<Company> | null) => {
          this.handleSearchResponse(response);
        },
        complete: () => {
          this.isLoading = false;
          this.isLoaded = true;
        }
      });
  }

  private updateInvestmentOptionLabels(): void {
    this.investmentStages = INVESTMENT_STAGES.map(option => ({
      ...option,
      label: this.translate.instant(option.label)
    }));
    this.investmentSizes = INVESTMENT_SIZES.map(option => ({
      ...option,
      label: this.translate.instant(option.label)
    }));
    this.investmentPreferences = INVESTMENT_PREFERENCES.map(option => ({
      ...option,
      label: this.translate.instant(option.label)
    }));
  }
  
  private handleSearchResponse(response: ApiResponse<Company> | null): void {
    this.isLoading = false;
    const cvrValue = this.businessForm.get('cvrNumber')?.value;
    if (!response?.data) {
      this.businessForm.reset({
        name: '',
        email: '',
        phoneNumber: '',
        cvrNumber: cvrValue,
        isCvrBasedRegistration: true,
        address: '',
        zipcode: '',
        city: '',
        country: '',
        websiteUrl: '',
        description: '',
        investmentStage: '',
        investmentSize: '',
        investmentPreference: '',
        industry: [],
        category: [],
        isCompanyAlreadyExist: false,
      });
      this.selectedIndustries = [];
      this.selectedCategories = [];
      this.selectedServices = [];
      this.services = [];
      this.showServices = false;
      this.companyProfileImage = null;
      this.base64Image = null;
      this.submitBtnTxt = this.translate.instant('profile.businessForm.save');
      this.isCvrTxtDisable = false;
      return;
    }
    const { data } = response;
    // Update company status properties for template binding
    this.isCompanyAlreadyExist = data.isCompanyAlreadyExist || false;
    this.isCompanyAlreadyClaimedByUser = data.isCompanyAlreadyClaimedByUser || false;
    this.isAssociated = data.isAssociated || false;
    this.isAdmin = data.isAdmin || false;
    this.isCompanyOpenToClaim = data.isCompanyOpenToClaim || false;

    if (data.cvrNumber === "0") {
      this.isCvrInvalid = true;
      return;
    } else {
      this.isCvrInvalid = false;
    }

    const patchData: any = {
      name: data.name && data.name.trim() ? data.name : this.businessForm.get('name')?.value,
      email: data.email || '',
      phoneNumber: data.phoneNumber || '',
      cvrNumber: data.cvrNumber || cvrValue,
      address: data.address || '',
      zipcode: data.zipcode || '',
      city: data.city || '',
      country: countries.find(x => x.code === data.country) ?? null,
      websiteUrl: data.websiteUrl || '',
      description: data.description || '',
      investmentStage: data.investmentStage || '',
      investmentSize: data.investmentSize || '',
      investmentPreference: data.investmentPreference || '',
      industry: data.companyIndustries ? data.companyIndustries.map((ci: CompanyIndustry) => this.industries.find(i => i.id === ci.industryId)) : [],
      category: data.companyCategories ? data.companyCategories.map((cc: CompanyCategory) => this.categories.find(c => c.id === cc.categoryId)) : [],
    };
    this.businessForm.patchValue(patchData, { emitEvent: false });
    //if (data?.id) this.companyId = data?.id;
    if (data?.companyIndustries) this.setSelectedCompanyIndustries(data?.companyIndustries);
    if (data?.companyCategories) this.setSelectedCompanyCategories(data?.companyCategories);
    this.companyProfileImage = data.imageUrl ?? '';
    this.cvr = data.cvrNumber || this.cvr;
    this.updateSubmitButtonText(data);
  }

  // private updateSubmitButtonText(company: Company): void {
  //   if (
  //     (!company.isCompanyAlreadyExist && !company.isCompanyAlreadyClaimedByUser) ||
  //     (company.isCompanyAlreadyExist && company.isAdmin)
  //   ) {
  //     this.submitBtnTxt = this.translate.instant('Save');
  //     this.isCvrTxtDisable = true;
  //     this.businessForm.get('cvrNumber')?.disable({ emitEvent: false });
  //   } else if (company.isCompanyAlreadyExist && !company.isCompanyAlreadyClaimedByUser &&  !company.isAssociated && !company.isAdmin) {
  //     this.submitBtnTxt = this.translate.instant('Join');
  //     this.businessForm.disable();
  //   } else if (
  //     (company.isCompanyAlreadyExist && !company.isCompanyAlreadyClaimedByUser && company.isCompanyOpenToClaim)
  //   ) {
  //     this.submitBtnTxt = this.translate.instant('Claim');
  //     this.businessForm.disable();
  //   }
  // }
  private updateSubmitButtonText(company: Company): void {
    const {
      isCompanyAlreadyExist,
      isCompanyAlreadyClaimedByUser,
      isCompanyOpenToClaim,
      isAdmin,
      isAssociated
    } = company;

    // --- SAVE ---
    if (
      (!isCompanyAlreadyExist && !isCompanyAlreadyClaimedByUser) ||
      (isCompanyAlreadyExist && (isAdmin || storage.getUserRole() === 'Promentum'))
    ) {
      this.submitBtnTxt = this.translate.instant('profile.businessForm.save');
      this.isCvrTxtDisable = true;
      this.businessForm.get('cvrNumber')?.disable({ emitEvent: false });
      return;
    }
    // --- CLAIM ---
    if (
      isCompanyAlreadyExist &&
      !isCompanyAlreadyClaimedByUser &&
      isCompanyOpenToClaim
    ) {
      this.submitBtnTxt = this.translate.instant('profile.businessForm.claim');
      this.businessForm.disable();
      this.disabled = true;
      return;
    }

    // --- JOIN ---
    if (
      isCompanyAlreadyExist &&
      !isCompanyAlreadyClaimedByUser &&
      !isAssociated &&
      !isAdmin &&
      !isCompanyOpenToClaim
    ) {
      this.submitBtnTxt = this.translate.instant('profile.businessForm.join');
      this.businessForm.disable();
      this.disabled = true;
      return;
    }



    // --- DEFAULT (fallback) ---
    this.isSubmitBtnVisible = false;
    this.disabled = true;
    this.businessForm.disable();
  }
  private handleSearchError(err: any): void {
    this.isLoading = false;
    // this._errorHandler.showMessage({
    //   severity: 'error',
    //   summary: 'Error',
    //   detail: this.translate.instant('common.searchError'),
    // });
  }

  private setupFormChangeTracking(): void {
    this.businessForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.isFormDirty = this.businessForm.dirty;
      });
  }

  canDeactivate(): boolean {
    if (this.isFormDirty) {
      this.showUnsavedChangesDialog = true;
      return false;
    }
    return true;
  }

  onUnsavedChangesConfirm(): void {
    //this.showUnsavedChangesDialog = false;
    //this.onSubmit();
    this.showUnsavedChangesDialog = false;
    this.isFormDirty = false;
    this.router.navigate(['/settings/account']);
    //this.businessForm.reset();
    // Allow navigation to proceed
    //window.history.back();
  }

  onUnsavedChangesDiscard(): void {
    this.showUnsavedChangesDialog = false;
    //this.isFormDirty = false;
    //this.businessForm.reset();
    // Allow navigation to proceed
    //window.history.back();
  }

  onBackClick(): void {
    if (this.isFormDirty) {
      this.showUnsavedChangesDialog = true;
    } else {
      this.router.navigate(['/settings/account']);
    }
  }
}