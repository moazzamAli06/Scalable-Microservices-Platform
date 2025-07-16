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
import { Company, CompanyIndustry, Industry, Service } from '@lib/interfaces';
import { CompanyService, ErrorHandlerService, UserService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, of, Subject, switchMap, takeUntil } from 'rxjs';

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
  selectedServices: any[] = [];
  countries: { name: string; code: string }[] = countries;
  industries: Industry[] = [];
  services: { label: string; items: Service[] }[] = [];
  constructor(
    private route: ActivatedRoute,
    private _fb: FormBuilder,
    private _companyService: CompanyService,
    private _errorHandler: ErrorHandlerService,
    private _userService: UserService,
    private router: Router,
    private translate: TranslateService
  ) {
    this.businessForm = this._fb.group({
      name: ['', [Validators.maxLength(200)]],
      // position: ['', [Validators.maxLength(50)]],
      email: ['', [formValidations.strictEmailValidator]],
      phoneNumber: ['', [Validators.required, Validators.maxLength(13)]],
      // countryCode: ['+45'],
      cvrNumber: [''],
      address: [''],
      zipcode: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(20)]],
      country: ['', Validators.required],
      industry: [[]],
      // services: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
      description: ['', Validators.maxLength(150)],
      isCompanyAlreadyExist: [false],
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

  getIndustriesAndCompany(): void {
    this._companyService
      .getIndustries()
      .pipe(
        distinctUntilChanged(),
        takeUntil(this.destroy$),
        switchMap(industries => {
          this.industries = industries.data.sort((a, b) => a.title.localeCompare(b.title));
          // Call getCompany only after industries are fetched
          if (this.companyId) {
            return this._companyService.getCompany(this.companyId, storage.getUserId());
          } else {
            return of(null);
          }
        }),
      )
      .subscribe(response => {
        if (response) {
          this.businessForm.patchValue(
            {
              ...response.data,
              country: countries.find(x => x.code === response.data.country),
              // countryCode: response.data.phoneNumber ? response.data.phoneNumber.split(' ')[0] : '+45',
              // phoneNumber: response.data.phoneNumber && response.data.phoneNumber.split(' ')[1],
            },
            { emitEvent: false }, // Prevent form control events
          );
          this.setSelectedCompanyIndustries(response.data.companyIndustries);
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
    this.getIndustriesAndCompany();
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
    this.setSelectedCompanyIndustries(data.companyIndustries);
    this.companyProfileImage = data.imageUrl ?? '';
    this.cvr = data.cvrNumber ?? '';

    // Update submit button text based on company status
    this.updateSubmitButtonText(data);
  }

  private updateSubmitButtonText(company: Company): void {
    if ((!company.isCompanyAlreadyClaimedByUser && !company.isCompanyAlreadyExist && company.ownerId === null) || (company.isCompanyAlreadyExist && company.ownerId === storage.getUserId())) {
      this.submitBtnTxt = this.translate.instant('Save');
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
