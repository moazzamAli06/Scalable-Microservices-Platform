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
  isPasswordChanged = false;
  hidePassword = true;
  hideConfirmPassword = true;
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
      const userEmail = params['userEmail'];
      console.log('Reset Password Token:', this.resetPasswordToken, userEmail);
    });
  }

  onSubmit(): void {
    if (this.forgotForm.invalid) {
      this.forgotForm.markAllAsTouched();
      return;
    }
    this.authService.resetPassword(this.forgotForm.value).subscribe(response => {
      if (response.succeeded) {
        this.isMailSent = true;
      }
    });
    console.log('Form Submitted', this.forgotForm.value);
  }

  resetPassword(): void {
    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }
    this.isMailSent = false;
    this.resetPasswordToken = '';
    this.isPasswordChanged = true;
    console.log('Reset Password Form Submitted', this.resetPasswordForm.value);
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }

  toggleConfirmPasswordVisibility(): void {
    this.hideConfirmPassword = !this.hideConfirmPassword;
  }
}
