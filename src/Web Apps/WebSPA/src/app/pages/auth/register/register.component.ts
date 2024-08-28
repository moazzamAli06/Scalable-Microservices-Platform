/* eslint-disable @typescript-eslint/no-empty-function */
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { formValidations } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    HeaderComponent,
    ReactiveFormsModule,
    RouterModule,
    PageTitleComponent,
    ButtonComponent,
    InputComponent,
  ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  signupForm: FormGroup;
  hidePassword = true;
  hideConfirmPassword = true;

  constructor(private _fb: FormBuilder, private _router: Router) {
    this.signupForm = this._fb.group(
      {
        name: ['', [Validators.required, Validators.maxLength(50)]],
        company: ['', [Validators.maxLength(50)]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.maxLength(20), formValidations.passwordValidator()]],
        confirmPassword: ['', Validators.required],
        terms: [false, Validators.requiredTrue],
      },
      { validators: formValidations.passwordMatchValidator },
    );
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }

  onSubmit(): void {
    if (this.signupForm.invalid) {
      this.signupForm.markAllAsTouched();
      return;
    }
    console.log('Form Submitted', this.signupForm.value);
    this._router.navigate(['/auth/interests']);
  }
}
