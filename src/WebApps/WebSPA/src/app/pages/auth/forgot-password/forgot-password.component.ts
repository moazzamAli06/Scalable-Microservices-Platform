import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { formValidations } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';
import { AuthService } from '@lib/services';
import { ResetPassword } from '@lib/interfaces';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [TranslateModule, ReactiveFormsModule, PageTitleComponent, HeaderComponent, InputComponent, ButtonComponent],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.css',
})
export class ForgotPasswordComponent implements OnInit {
  forgotForm: FormGroup;
  resetPasswordForm: FormGroup;
  isMailSent = false;
  resetPasswordToken = '';
  userEmail = '';
  isPasswordChanged = false;
  hidePassword = true;
  hideConfirmPassword = true;
  isLoading = false;
  isResending = false;
  isResetting = false;
  constructor(private _fb: FormBuilder, private route: ActivatedRoute, private authService: AuthService) {
    this.forgotForm = this._fb.group({
      email: ['', [Validators.required, Validators.email]],
    });
    this.resetPasswordForm = this._fb.group(
      {
        password: ['', [Validators.required, Validators.maxLength(20), formValidations.passwordValidator()]],
        confirmPassword: ['', Validators.required],
      },
      { validators: formValidations.passwordMatchValidator },
    );
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.resetPasswordToken = params['userCode'];
      this.userEmail = params['userEmail'];
      //console.log('Reset Password Token:', this.resetPasswordToken, this.userEmail);
    });
  }

  onSubmit(): void {
    if (this.forgotForm.invalid) {
      this.forgotForm.markAllAsTouched();
      return;
    }
    this.isLoading = true;
    this.authService.forgotPassword(this.forgotForm.value).subscribe({
      next: response => {
        if (response.succeeded) {
          this.isMailSent = true;
        }
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
    //console.log('Form Submitted', this.forgotForm.value);
  }

  resendForgotPasswordEmail(): void {
    this.isResending = true;
    this.authService.forgotPassword(this.forgotForm.value).subscribe({
      next: response => {
        if (response.succeeded) {
          this.isMailSent = true;
        }
        this.isResending = false;
      },
      error: () => {
        this.isResending = false;
      }
    });
  }

  resetPassword(): void {
    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }
    this.isResetting = true;
    const resetPasswordModel: ResetPassword = {
      code: this.resetPasswordToken,
      email: this.userEmail,
      newPassword: this.resetPasswordForm.get('password')?.value ?? '',
    };
    this.authService.resetPassword(resetPasswordModel).subscribe({
      next: response => {
        if (response.succeeded) {
          this.isMailSent = false;
          this.resetPasswordToken = '';
          this.isPasswordChanged = true;
          //console.log('Reset Password Form Submitted', this.resetPasswordForm.value);
        }
        this.isResetting = false;
      },
      error: () => {
        this.isResetting = false;
      }
    });
    this.isMailSent = false;
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }
}
