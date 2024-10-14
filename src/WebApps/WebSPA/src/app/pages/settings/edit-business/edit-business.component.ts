import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { countries, services, industries } from '@lib/constants';
import { AuthService } from '@lib/services';
import { formValidations } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { MultiSelectModule } from 'primeng/multiselect';
import { DropdownModule } from 'primeng/dropdown';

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
export class EditBusinessComponent {
  businessForm: FormGroup;
  countries: { name: string; code: string }[] = countries;
  industries: { label: string; value: string }[] = industries;
  services: { label: string; items: { label: string; value: string }[] }[] = services;
  constructor(private _fb: FormBuilder, private _router: Router, private _authService: AuthService) {
    this.businessForm = this._fb.group({
      companyName: ['', [Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      address: [''],
      zip: ['', [Validators.maxLength(10)]],
      city: ['', [Validators.maxLength(10)]],
      country: [''],
      industory: [[]],
      services: [[]],
      website: ['', formValidations.urlValidator()],
    });
  }

  onSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }
  }
}
