import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AlertComponent } from '@lib/components/shared/alert/alert.component';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { AuthService } from '@lib/services';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    ReactiveFormsModule,
    PageTitleComponent,
    HeaderComponent,
    InputComponent,
    ButtonComponent,
    AlertComponent,
  ],
  templateUrl: './login.component.html',
})
export class LoginComponent implements OnInit {
  @Input() returnUrl!: string;
  loginForm: FormGroup;
  hidePassword = true;
  alertMessage = '';
  alertType: 'success' | 'error' | 'warning' = 'success';

  constructor(
    private _fb: FormBuilder,
    private _router: Router,
    private _authService: AuthService,
    private _errorHanlder: ErrorHandlerService,
  ) {
    this.loginForm = this._fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.maxLength(20)]],
      remember: [false],
    });
  }

  ngOnInit(): void {
    this._errorHanlder.alert$.subscribe(alert => {
      if (alert) {
        this.alertMessage = alert.message;
        this.alertType = alert.type;
      }
    });
  }

  togglePasswordVisibility(): void {
    this.hidePassword = !this.hidePassword;
  }
  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    console.log('Form Submitted', this.loginForm.value);
    this._authService
      .login({ email: this.loginForm.value.email, password: this.loginForm.value.password })
      .subscribe(response => {
        if (response.succeeded) {
          storage.setItem('appSession', {
            accessToken: response?.data.accessToken,
            refreshToken: response?.data.refreshToken,
          });
          this._authService.isAuthenticated$.next(true);
          this._router.navigate(['/']);
        }
      });
  }
}
