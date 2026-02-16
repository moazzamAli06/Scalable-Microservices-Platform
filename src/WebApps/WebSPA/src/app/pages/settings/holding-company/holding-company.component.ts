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
import { countries } from '@lib/constants';
import { CompanyIndustry, Industry } from '@lib/interfaces';
import { CompanyService, ErrorHandlerService, UserService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { DropdownModule } from 'primeng/dropdown';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';
import { distinctUntilChanged, of, Subject, switchMap, takeUntil } from 'rxjs';

@Component({
  selector: 'app-holding-company',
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
  ],
  templateUrl: './holding-company.component.html',
  styleUrl: './holding-company.component.css',
})
export class HoldingCompanyComponent implements OnInit, OnDestroy {
  businessForm: FormGroup;
  companyId!: string; // Holds the ID from the route
  private destroy$ = new Subject<void>();
  showServices = false;
  businessCompanyId!: string;
  isCropperVisible = false;
  imageChangedEvent: any = null;
  companyProfileImage: any = null;
  tempCompanyImage: any = null;
  base64Image: string | null = null;
  countries: { name: string; code: string }[] = countries;
  industries: Industry[] = [];
  selectedIndustries: string[] = [];
  isLoading = false;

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
      name: ['', [Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      email: ['', [formValidations.strictEmailValidator]],
      phoneNumber: ['', [Validators.required, Validators.maxLength(13)]],
      // countryCode: ['+45'],
      address: [''],
      zipcode: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(10)]],
      country: ['', Validators.required],
      industry: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
      description: ['', Validators.maxLength(150)],
    });
  }

  ngOnInit(): void {
    // Retrieve the 'id' parameter from the route
    if (this.route.snapshot.paramMap) this.companyId = this.route.snapshot.paramMap.get('id') || '';
    this.getUser();
    this.getIndustriesAndCompany();
    /* if (this.companyId) {
      this._companyService
        .getCompany(this.companyId)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response) {
            this.businessForm.patchValue(
              {
                ...response.data,
                country: countries.find(x => x.code === response.data.country),
              },
              { emitEvent: false }, // Prevent form control events
            );
            this.companyProfileImage = response.data.imageUrl;
          }
        });
    } */
  }

  getIndustriesAndCompany(): void {
    this._companyService
      .getIndustries()
      .pipe(
        distinctUntilChanged(),
        takeUntil(this.destroy$),
        switchMap(industries => {
          if (industries.data.length > 0) {
            this.industries = industries.data.sort((a, b) => a.title.localeCompare(b.title));
          }
          // Call getCompany only after industries are fetched
          if (this.companyId) {
            return this._companyService.getCompany(this.companyId,storage.getUserId());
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
        }
      });
  }

  getUser(): void {
    this._userService.getUserProfileInfo(storage.getUserId()).subscribe({
      next: response => {
        if (response.success) {
          if (response.data?.businessCompanyId) this.businessCompanyId = response.data?.businessCompanyId;
        }
      },
      error: err => {
        console.error('Error fetching user profile:', err);
      },
    });
  }

  onSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    const formData = {
      ...this.businessForm.value,
      id: this.companyId,
      companyType: 0,
      // phoneNumber: `${this.businessForm.value.countryCode} ${this.businessForm.value.phoneNumber}`,
      country: this.businessForm.value.country.code,
      imageUrl: this.companyProfileImage,
      userId: storage.getUserId(),
      companyIndustries: this.getSelectedCompanyIndustries(),
    };
    if (this.companyId) {
      this._companyService
        .updateCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: response => {
            if (response.success) {
              this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.genericSuccess') });
            } else {
              this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
            }
            this.isLoading = false;
          },
          error: () => {
            this.isLoading = false;
          }
        });
    } else {
      this._companyService
        .createCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: response => {
            if (response.success) {
              this.companyId = response.data.id;
              this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.genericSuccess') });
              if (this.tempCompanyImage) {
                this.uploadImage(this.tempCompanyImage);
              } else {
                setTimeout(() => {
                  this.router.navigate([`/settings/edit-holding/${this.companyId}`]);
                }, 500);
              }
            } else {
              this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
            }
            this.isLoading = false;
          },
          error: () => {
            this.isLoading = false;
          }
        });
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageUploadSuccess') });
          }
          if (this.tempCompanyImage) {
            this.tempCompanyImage = null;
            setTimeout(() => {
              this.router.navigate([`/settings/edit-holding/${this.companyId}`]);
            }, 500);
          }
        } else {
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageUploadError') });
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
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageRemoveSuccess') });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageRemoveError') });
          }
        });
    } else {
      this.base64Image = null;
    }
  }

  onChangeIndustries(e: any): void {
    if (e.value.length) {
      this.selectedIndustries = e.value.map((x: { id: string }) => x.id);
    }
  }

  setSelectedCompanyIndustries(companyIndustries: CompanyIndustry[]): void {
    if (!companyIndustries.length) {
      return;
    }

    // Map the selected industries
    const selectedIndustries = companyIndustries.map(
      (industry: any) => this.industries.find((x: Industry) => x.id === industry.industryId), // Check if the industry exists in the list
    ); // Map the selected industries
    this.selectedIndustries = selectedIndustries.map((x: any) => x.id);
    if (selectedIndustries.length > 0) {
      this.showServices = true;
    }
    // Update the form controls with the selected industries and services
    this.businessForm.patchValue({
      industry: selectedIndustries, // Set the selected industries
    });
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
        // Return the correct format for the industry
      });
    }
    return []; // Return an empty array if no industries are selected
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
