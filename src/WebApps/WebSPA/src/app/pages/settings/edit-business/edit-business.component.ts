import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { countries } from '@lib/constants';
import { CompanyService, ErrorHandlerService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { MultiSelectModule } from 'primeng/multiselect';
import { DropdownModule } from 'primeng/dropdown';
import { distinctUntilChanged, Subject, takeUntil, switchMap, of } from 'rxjs';
import { CompanyIndustry, Industry, Service } from '@lib/interfaces';
import { ActivatedRoute } from '@angular/router';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';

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
  ],
  templateUrl: './edit-business.component.html',
})
export class EditBusinessComponent implements OnInit, OnDestroy {
  businessForm: FormGroup;
  companyId!: string; // Holds the ID from the route
  private destroy$ = new Subject<void>();
  showServices = false;
  isCropperVisible = false;
  imageChangedEvent: any = null;
  companyProfileImage: any = null;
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
  ) {
    this.businessForm = this._fb.group({
      name: ['', [Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      address: [''],
      zipcode: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(10)]],
      country: ['', Validators.required],
      industry: [[]],
      services: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
    });
  }

  ngOnInit(): void {
    // Retrieve the 'id' parameter from the route
    if (this.route.snapshot.paramMap) this.companyId = this.route.snapshot.paramMap.get('id') || '';
    this.getIndustriesAndCompany();
  }

  getIndustriesAndCompany(): void {
    this._companyService
      .getIndustries()
      .pipe(
        distinctUntilChanged(),
        takeUntil(this.destroy$),
        switchMap(industries => {
          if (industries.data.length > 0) {
            this.industries = industries.data;
          }
          // Call getCompany only after industries are fetched
          if (this.companyId) {
            return this._companyService.getCompany(this.companyId);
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
            },
            { emitEvent: false }, // Prevent form control events
          );
          this.setSelectedCompanyIndustries(response.data.companyIndustries);
          this.companyProfileImage = response.data.imageUrl;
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
      position: 0,
      companyType: 1,
      country: this.businessForm.value.country.code,
      imageUrl: this.companyProfileImage,
      userId: storage.getUserId(),
      companyIndustries: this.getSelectedCompanyIndustries(),
    };
    if (this.companyId) {
      this._companyService
        .updateCompany(formData)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.setSelectedCompanyIndustries(response.data.companyIndustries);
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
            this.setSelectedCompanyIndustries(response.data.companyIndustries);
            this.companyId = response.data.id;
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: response.message });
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
        const selectedServices =
          this.businessForm.value.services.length > 0
            ? this.businessForm.value.services.filter(
                (service: { industryId: string }) => service.industryId === industryId,
              )
            : [];

        if (this.companyId) {
          return {
            industryId: industryId,
            companyId: this.companyId,
            companyServices: selectedServices.map((service: { id: string }) => ({
              industryId: industryId,
              serviceId: service.id,
              companyId: this.companyId,
            })),
          };
        } else {
          return {
            industryId: industryId,
            companyId: null,
            companyServices: selectedServices.map((service: { id: string }) => ({
              industryId: industryId,
              serviceId: service.id,
              companyId: null,
            })),
          };
        }
        // Return the correct format for the industry
      });
    }
    return []; // Return an empty array if no industries are selected
  }

  setSelectedCompanyIndustries(companyIndustries: CompanyIndustry[]): void {
    if (this.companyId) {
      this.selectedIndustries = [];
      let selectedServices: any[] = []; // To store the services related to selected industries

      // Map the selected industries
      const selectedIndustries = companyIndustries.map(
        (industry: any) => this.industries.find((x: Industry) => x.id === industry.industryId), // Check if the industry exists in the list
      ); // Map the selected industries
      const selectedServicesId = companyIndustries.flatMap((industry: any) =>
        industry.companyServices.map((service: any) => service.serviceId),
      );
      selectedServices = selectedServicesId.map((serviceId: any) =>
        selectedIndustries.find((x: any) => x.id === serviceId),
      );
      selectedServices = selectedIndustries
        .map((x: any) => x.services.map((y: any) => selectedServicesId.find(id => y.id === id)))
        .flat();
      console.log('selectedServices', selectedServices);
      console.log('selectedIndustries', selectedIndustries);
      if (selectedIndustries.length > 0) {
        this.showServices = true;
      }
      // Update the form controls with the selected industries and services
      this.businessForm.patchValue({
        industry: selectedIndustries, // Set the selected industries
        services: selectedServices, // Set the selected services
      });
    } else {
      // Reset selected industries and services
      this.selectedIndustries = [];

      this.selectedIndustries = companyIndustries.map((industry: any) => industry.industryId);

      const selectedServices = companyIndustries.flatMap((industry: any) =>
        industry.companyServices.map((service: any) => service.serviceId),
      );
      // companyIndustries.forEach(industry => {
      //   // Add the industry to the selected industries list
      //   this.selectedIndustries.push(industry.industryId);

      //   // Add the services related to this industry
      //   industry.companyServices.forEach(service => {
      //     selectedServices.push({
      //       serviceId: service.serviceId,
      //       companyId: industry.companyId,
      //     });
      //   });
      // });

      // Update the form controls with the selected industries and services
      this.businessForm.patchValue({
        industry: this.selectedIndustries,
        services: selectedServices,
      });
    }
  }

  onChangeIndustries(e: any): void {
    if (e.value.length) {
      this.services = e.value
        .map((x: { services: Service[]; title: string }) => ({ items: x.services, label: x.title }))
        .flat();
      this.selectedIndustries = e.value.map((x: { id: string }) => x.id);
      this.showServices = true;
      this.onChangeServices(e);
      // this.services = this.originalIndustries.data.map(x => x.services).flat();
    }
    if (!e.value.length) {
      this.showServices = !this.showServices;
    }
  }

  onChangeServices(e: any): void {
    if (e.value.length) {
      this.selectedServices = e.value.map((x: { id: string }) => x.id);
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
