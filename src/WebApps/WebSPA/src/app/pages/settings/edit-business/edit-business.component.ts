import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { countries } from '@lib/constants';
import { CompanyService, ErrorHandlerService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { MultiSelectModule } from 'primeng/multiselect';
import { DropdownModule } from 'primeng/dropdown';
import { distinctUntilChanged, Subject, takeUntil } from 'rxjs';
import { Industory, Service } from '@lib/interfaces';
import { ActivatedRoute } from '@angular/router';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MultiSelectModule,
    TranslateModule,
    CardComponent,
    ReactiveFormsModule,
    ViewToggleComponent,
    ButtonComponent,
    InputComponent,
    DropdownModule,
  ],
  templateUrl: './edit-business.component.html',
})
export class EditBusinessComponent implements OnInit, OnDestroy {
  businessForm: FormGroup;
  companyId!: string; // Holds the ID from the route
  private destroy$ = new Subject<void>();
  showServices = false;
  companyProfileImage:any = null;
  selectedIndustries: string[] = [];
  selectedServices: string[] = [];
  countries: { name: string; code: string }[] = countries;
  industories: Industory[] = [];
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
      country: [''],
      industory: [[]],
      services: [[]],
      websiteUrl: ['', formValidations.urlValidator()],
    });
  }

  ngOnInit(): void {
    debugger;
    // Retrieve the 'id' parameter from the route
    if(this.route.snapshot.paramMap)
      this.companyId = this.route.snapshot.paramMap.get('id') || '';
    if(this.companyId)
      this.setFormValues();
    this.getIndustories();
  }

  setFormValues(): void {
    this._companyService
      .getCompany(this.companyId)
      .pipe(distinctUntilChanged(), takeUntil(this.destroy$))
      .subscribe(response => {
        if (response) {
          this.businessForm.patchValue(
            {
              ...response.data
            },
            { emitEvent: false },
          ); // Prevent form control events
          this.companyProfileImage = response.data.imageUrl;
        }
      });
  }

  getIndustories(): void {
    this._companyService
      .getIndustories()
      .pipe(distinctUntilChanged(), takeUntil(this.destroy$))
      .subscribe(industories => {
        if (industories.data.length > 0) {
          this.industories = industories.data;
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
      country: this.businessForm.value.country.code,
      userId: storage.getUserId(),
      companyIndustries: this.getSelectedCompanyIndustries(),
    };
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
  }

  getSelectedCompanyIndustries(): any {
    if (this.selectedIndustries.length) {
      return this.selectedIndustries.map(industryId => {
        // Filter services related to the current industry
        const selectedServices = this.businessForm.value.services.filter(
          (service: { industryId: string }) => service.industryId === industryId
        );
  
        // Return the correct format for the industry
        return {
          industryId: industryId,
          companyId: this.companyId,
          companyServices: selectedServices.map((service: { id: string }) => ({
            serviceId: service.id,
            companyId: this.companyId,
          })),
        };
      });
    }
    return []; // Return an empty array if no industries are selected
  }

  onChangeIndustories(e: any): void {
    if (e.value.length) {
      this.services = e.value
        .map((x: { services: Service[]; title: string }) => ({ items: x.services, label: x.title }))
        .flat();
      this.selectedIndustries = e.value.map((x: { id: string }) => x.id);
      this.showServices = true;
      this.onChangeServices(e);
      // this.services = this.originalIndustories.data.map(x => x.services).flat();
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
