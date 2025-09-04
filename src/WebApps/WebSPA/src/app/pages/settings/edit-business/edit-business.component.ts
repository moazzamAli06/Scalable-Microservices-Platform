/* eslint-disable indent */
/* eslint-disable @typescript-eslint/no-explicit-any */
import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { SearchBarComponent } from '@lib/components/shared/search-bar/search-bar.component';
import { countries } from '@lib/constants';
import { Company, CompanyIndustry, Industry, Service, Category, CompanyCategory } from '@lib/interfaces';
import { CompanyService, ErrorHandlerService, UserService, CategoryService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, of, Subject, switchMap, takeUntil, forkJoin } from 'rxjs';

// Enum values as objects for display
const INVESTMENT_STAGES = [
  { value: 1, label: 'Early Stage' },
  { value: 2, label: 'Late Stage' },
  { value: 3, label: 'Turnaround' }
];
const INVESTMENT_SIZES = [
  { value: 1, label: 'Up to 250k' },
  { value: 2, label: 'Above 1M' },
  { value: 3, label: 'Below 1M' }
];
const INVESTMENT_PREFERENCES = [
  { value: 1, label: 'Venture Capital Cases' },
  { value: 2, label: 'Traditional Cases' }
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
    ImgCropperComponent,
    FloatLabelModule,
    SearchBarComponent,
  ],
  templateUrl: './edit-business.component.html',
})
export class EditBusinessComponent implements OnInit, OnDestroy {
  businessForm: FormGroup;
  companyId!: string; // Holds the ID from the route
  holdingCompanyId!: string;
  submitBtnTxt:string = this.translate.instant('Save');
  cvr: string = '';
  isCvrTxtDisable: boolean = false;
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();
  search = '';
  isLoading = false;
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
      name: ['', [Validators.maxLength(200)]],
      // position: ['', [Validators.maxLength(50)]],
      email: ['', [formValidations.strictEmailValidator]],
      phoneNumber: ['', [Validators.maxLength(13)]],
      // countryCode: ['+45'],
      cvrNumber: [''],
      address: [''],
      zipcode: ['', [Validators.maxLength(10)]],
      //position: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(20)]],
      country: ['', Validators.required],
      industry: [[]],
      category:[[]],
      // services: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
      description: ['', Validators.maxLength(500)],
      isCompanyAlreadyExist: [false],
      investmentStage: [''],
      investmentSize: [''],
      investmentPreference: [''],
    });
  }

  ngOnInit(): void {
    // Initialize component state
    this.initializeComponent();

    // Set up search observable pipeline
    this.setupSearchPipeline();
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
  forkJoin({
    industries: this._companyService.getIndustries(),
    categories: this._categoryService.getCategories()
  })
    .pipe(
      takeUntil(this.destroy$),

      /* After both calls finish… */
      switchMap(({ industries, categories }) => {
        // Save & sort the lists for your UI
        this.industries = industries.data.sort((a, b) =>
          a.title.localeCompare(b.title)
        );
        this.categories = categories.data.sort((a, b) =>
          a.name.localeCompare(b.name)
        );

        // Only call getCompany if we have a companyId
        return this.companyId
          ? this._companyService.getCompany(this.companyId, storage.getUserId())
          : of(null);
      })
    )
    .subscribe(response => {
      if (response) {
        this.businessForm.patchValue(
          {
            ...response.data,
            country: countries.find(x => x.code === response.data.country),
            investmentStage: response.data.investmentStage || '',
            investmentSize: response.data.investmentSize || '',
            investmentPreference: response.data.investmentPreference || '',
          },
          { emitEvent: false } // keep form events quiet
        );
        if (response?.data?.companyIndustries) this.setSelectedCompanyIndustries(response?.data?.companyIndustries);
        if (response?.data?.companyCategories) this.setSelectedCompanyCategories(response?.data?.companyCategories);
        
        this.companyProfileImage = response.data.imageUrl;
        this.cvr = response.data.cvrNumber;
        this.updateSubmitButtonText(response.data);
      }
    });
}

  onSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }
    const formData = {
      ...this.businessForm.value,
      id: this.companyId,
      companyType: 1,
      // phoneNumber: `${this.businessForm.value.countryCode} ${this.businessForm.value.phoneNumber}`,
      country: this.businessForm.value.country.code,
      imageUrl: this.companyProfileImage,
      userId: storage.getUserId(),
      companyIndustries: this.getSelectedCompanyIndustries(),
      companyCategories: this.getSelectedCompanyCategories(),
      investmentStage: this.businessForm.value.investmentStage ? this.businessForm.value.investmentStage : null,
      investmentSize: this.businessForm.value.investmentSize ? this.businessForm.value.investmentSize: null,
      investmentPreference: this.businessForm.value.investmentPreference ? this.businessForm.value.investmentPreference: null,
    };
    /* const selectedServices =
      formData.services.length > 0 ? formData.services.map((service: { id: string }) => service.id) : []; 
    formData.services = selectedServices; */
    // const selectedIndustries =
    //   formData.industry.length > 0 ? formData.industry.map((industry: { id: string }) => industry.id) : [];
    //formData.industry = selectedIndustries;
    if (this.companyId) {
      this._companyService
        .updateCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            if (response?.data?.companyIndustries) this.setSelectedCompanyIndustries(response?.data?.companyIndustries);
            if (response?.data?.companyCategories) this.setSelectedCompanyCategories(response?.data?.companyCategories);
            
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
          }
        });
    } else {
      this._companyService
        .createCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            if (response?.data?.companyIndustries) this.setSelectedCompanyIndustries(response?.data?.companyIndustries);
            if (response?.data?.companyCategories) this.setSelectedCompanyCategories(response?.data?.companyCategories);
            this.companyId = response.data.id;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
            if (this.tempCompanyImage) {
              this.uploadImage(this.tempCompanyImage);
            } else {
              setTimeout(() => {
                this.router.navigate([`/settings/edit-business/${this.companyId}`]);
              }, 500);
            }
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
          }
        });
    }
  }

  getSelectedCompanyIndustries(): any {
    if (this.selectedIndustries.length) {
      return this.selectedIndustries.map(industryId => {
        // Filter services related to the current industry
        /*         const selectedServices =
          this.businessForm.value.services.length > 0
            ? this.businessForm.value.services.filter(
                (service: { industryId: string }) => service.industryId === industryId,
              )
            : [];
 */
        if (this.companyId) {
          return {
            industryId: industryId,
            companyId: this.companyId,
            /* companyServices: selectedServices.map((service: { id: string }) => ({
              industryId: industryId,
              serviceId: service.id,
              companyId: this.companyId,
            })), */
          };
        } else {
          return {
            industryId: industryId,
            companyId: null,
            /*  companyServices: selectedServices.map((service: { id: string }) => ({
              industryId: industryId,
              serviceId: service.id,
              companyId: null,
            })), */
          };
        }
        // Return the correct format for the industry
      });
    }
    return []; // Return an empty array if no industries are selected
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
        // Return the correct format for the industry
      });
    }
    return []; // Return an empty array if no industries are selected
  }

  setSelectedCompanyCategories(companyCategories: CompanyCategory[]): void {
    if (!companyCategories.length) {
      return;
    }
    // Map the selected industries
    const selectedCategories = companyCategories.map(
      (category: any) => this.categories.find((x: Category) => x.id === category.categoryId), // Check if the industry exists in the list
    ); // Map the selected industries
    
    this.selectedCategories = selectedCategories.map((x: any) => x.id);
    
    // Update the form controls with the selected industries and services
    this.businessForm.patchValue({
      category: selectedCategories, // Set the selected industries
      // services: this.selectedServices, // Set the selected services
    });
  }

  setSelectedCompanyIndustries(companyIndustries: CompanyIndustry[]): void {
    if (!companyIndustries.length) {
      return;
    }
    let selectedServices: any[] = []; // To store the services related to selected industries

    // Map the selected industries
    const selectedIndustries = companyIndustries.map(
      (industry: any) => this.industries.find((x: Industry) => x.id === industry.industryId), // Check if the industry exists in the list
    ); // Map the selected industries
    this.services = selectedIndustries.map((x: any) => ({ items: x.services, label: x.title })).flat();
    this.selectedIndustries = selectedIndustries.map((x: any) => x.id);
    const selectedServicesId = companyIndustries.flatMap((industry: any) =>
      industry.companyServices.map((service: any) => service.serviceId),
    );
    selectedServices = selectedServicesId.map((serviceId: any) =>
      selectedIndustries.find((x: any) => x.id === serviceId),
    );
    selectedServices = selectedIndustries
      .map((x: any) => x.services.map((y: any) => selectedServicesId.find(id => y.id === id)))
      .flat()
      .filter(serv => serv);

    this.selectedServices = selectedIndustries
      .flatMap(industry => industry?.services)
      .filter(service => selectedServices.includes(service?.id));
    if (selectedIndustries.length > 0) {
      this.showServices = true;
    }
    // Update the form controls with the selected industries and services
    this.businessForm.patchValue({
      industry: selectedIndustries, // Set the selected industries
      // services: this.selectedServices, // Set the selected services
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
      // this.onChangeServices(e);
    }
    if (!e.value.length) {
      this.showServices = !this.showServices;
    }
  }

  onChangeServices(e: any): void {
    if (e.value.length) {
      const industries = this.selectedIndustries.map((industryId: any) =>
        this.industries.find((x: any) => x.id === industryId),
      );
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
      if (this.companyId) {
        this.uploadImage(file);
      } else {
        this.tempCompanyImage = file;
      }
    }
    // Handle the cropped file (e.g., upload or display it)
    this.isCropperVisible = false; // Close the cropper after handling the file
  }

  uploadImage(file: File): void {
    this._companyService
      .updateProfileWithImage(this.companyId, file)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this.companyProfileImage = response.data;
          if (!this.tempCompanyImage) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
          }
          if (this.tempCompanyImage) {
            this.tempCompanyImage = null;
            setTimeout(() => {
              this.router.navigate([`/settings/edit-business/${this.companyId}`]);
            }, 500);
          }
        } else {
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  removeProfileImage(): void {
    if (this.companyProfileImage) {
      this._companyService
        .removeProfileImage(this.companyId)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.companyProfileImage = null;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
          }
        });
    } else {
      this.base64Image = null;
    }
  }

  onSearchInput(input: string): void {
    this.searchSubject.next(input);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }


  private initializeComponent(): void {
    // Safely retrieve companyId from route parameters
    this.companyId = this.route.snapshot.paramMap.get('id') ?? '';

    // Fetch initial data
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
          return this.search 
            ? this._companyService.getCompanyByCvrNumber(this.search)
            : of(null);
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: (response: ApiResponse<Company> | null) => {
          this.handleSearchResponse(response);
        },
        error: (err: any) => {
          this.handleSearchError(err);
        },
        complete: () => {
          // Optional: Handle completion if needed
          this.isLoading = false;
        }
      });
  }

  private handleSearchResponse(response: ApiResponse<Company> | null): void {
    this.isLoading = false;
    
    if (!response?.data) {
      // Clear form when no data is received
      this.businessForm.reset({}, { emitEvent: false });
      return;
    }

    const { data } = response;
    
    // Update form with company data
    this.businessForm.patchValue(
      {
        ...data,
        country: countries.find(x => x.code === data.country) ?? null,
      },
      { emitEvent: false }
    );

    // Update component state
    if (data?.companyIndustries) this.setSelectedCompanyIndustries(data?.companyIndustries);
    if (data?.companyCategories) this.setSelectedCompanyCategories(data?.companyCategories);
    this.companyProfileImage = data.imageUrl ?? '';
    this.cvr = data.cvrNumber ?? '';

    // Update submit button text based on company status
    this.updateSubmitButtonText(data);
  }

  private updateSubmitButtonText(company: Company): void {
    if ((!company.isCompanyAlreadyClaimedByUser && !company.isCompanyAlreadyExist && company.ownerId === null) || (company.isCompanyAlreadyExist && company.ownerId === storage.getUserId())) {
      this.submitBtnTxt = this.translate.instant('Save');
      this.isCvrTxtDisable = true;
    } else if (!company.isCompanyAlreadyClaimedByUser && company.isCompanyAlreadyExist && company.ownerId !== null) {
      this.submitBtnTxt = this.translate.instant('Join');
      this.businessForm.disable();
    } else if (!company.isCompanyAlreadyClaimedByUser && company.isCompanyAlreadyExist && company.ownerId === null) {
      this.submitBtnTxt = this.translate.instant('Claim');
      this.businessForm.disable();
    }else if (company.isCompanyAlreadyClaimedByUser && company.isCompanyAlreadyExist && company.ownerId === null) {
      this.submitBtnTxt = this.translate.instant('Claim');
      this.businessForm.disable();
    }
  }

  private handleSearchError(err: any): void {
    this.isLoading = false;
    const errorMessage = err?.message || 'An error occurred while fetching company data';
    
    this._errorHandler.showMessage({
      severity: 'error',
      summary: 'Error',
      detail: errorMessage,
    });
  }
}
