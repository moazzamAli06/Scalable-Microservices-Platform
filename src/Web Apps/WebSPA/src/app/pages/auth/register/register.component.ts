/* eslint-disable @typescript-eslint/no-empty-function */
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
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
        password: ['', [Validators.required, Validators.maxLength(20), this.passwordValidator()]],
        confirmPassword: ['', Validators.required],
        terms: [false, Validators.requiredTrue],
      },
      { validators: this.passwordMatchValidator },
    );
  }

  passwordValidator(): ValidatorFn {
    return (control): ValidationErrors | null => {
      if (!control.value) return null;

      const isValid =
        /[A-Z]/.test(control.value) &&
        /[0-9]/.test(control.value) &&
        /[!@#$%^&*(),.?":{}|<>]/.test(control.value) &&
        control.value.length >= 8;

      return isValid ? null : { passwordStrength: true };
    };
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }

  // Custom validator to check if password and confirm password match
  passwordMatchValidator(form: FormGroup): { missmatch: true } | null {
    return form.get('password')?.value === form.get('confirmPassword')?.value ? null : { missmatch: true };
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
