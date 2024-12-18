/* eslint-disable indent */
/* eslint-disable @typescript-eslint/no-explicit-any */
import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { countries } from '@lib/constants';
import { CompanyService, ErrorHandlerService, UserService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { MultiSelectModule } from 'primeng/multiselect';
import { DropdownModule } from 'primeng/dropdown';
import { Subject, takeUntil } from 'rxjs';
import { ActivatedRoute } from '@angular/router';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { FloatLabelModule } from 'primeng/floatlabel';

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
  countries: { name: string; code: string }[] = countries;
  constructor(
    private route: ActivatedRoute,
    private _fb: FormBuilder,
    private _companyService: CompanyService,
    private _errorHandler: ErrorHandlerService,
    private _userService: UserService,
  ) {
    this.businessForm = this._fb.group({
      name: ['', [Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      address: [''],
      zipcode: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(10)]],
      country: ['', Validators.required],
      websiteUrl: ['', formValidations.urlValidator()],
    });
  }

  ngOnInit(): void {
    // Retrieve the 'id' parameter from the route
    if (this.route.snapshot.paramMap) this.companyId = this.route.snapshot.paramMap.get('id') || '';
    this.getUser();
    if (this.companyId) {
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
    }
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
    const formData = {
      ...this.businessForm.value,
      id: this.companyId,
      companyType: 0,
      country: this.businessForm.value.country.code,
      imageUrl: this.companyProfileImage,
      userId: storage.getUserId(),
    };
    if (this.companyId) {
      this._companyService
        .updateCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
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
            this.companyId = response.data.id;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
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

  handleCroppedFile(file: File): void {
    if (file) {
      this._companyService
        .updateProfileWithImage(this.companyId, file)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.companyProfileImage = response.data;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
          } else {
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: response.message });
          }
        });
    }
    // Handle the cropped file (e.g., upload or display it)
    this.isCropperVisible = false; // Close the cropper after handling the file
  }

  removeProfileImage(): void {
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
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
