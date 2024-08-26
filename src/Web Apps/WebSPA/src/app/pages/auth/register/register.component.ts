import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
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
  ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  signupForm: FormGroup;
  hidePassword = true; // Control the visibility of the password
  hideConfirmPassword = true; // Control the visibility of the confirm password
  constructor(private _fb: FormBuilder, private _router: Router) {
    this.signupForm = this._fb.group(
      {
        name: ['', [Validators.required, Validators.maxLength(50)]],
        company: ['', [Validators.maxLength(50)]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.maxLength(20), this.passwordValidator()]],
        confirmPassword: ['', [Validators.required]],
        terms: [false, [Validators.requiredTrue]],
      },
      { validators: this.passwordMatchValidator },
    );
  }

  passwordValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value: string = control.value as string;

      if (!value) {
        return null; // if the control is empty, no error
      }

      const hasUpperCase = /[A-Z]/.test(value);
      const hasNumeric = /[0-9]/.test(value);
      const hasSpecialChar = /[!@#$%^&*(),.?":{}|<>]/.test(value);
      const isValidLength = value.length >= 8;

      const isPasswordValid = hasUpperCase && hasNumeric && hasSpecialChar && isValidLength;

      return !isPasswordValid ? { passwordStrength: true } : null;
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
      this.signupForm.markAllAsTouched(); // Mark all controls as touched to trigger validation messages
      return;
    }
    console.log('Form Submitted', this.signupForm.value);
    this._router.navigate(['/auth/interests']);
  }
}
