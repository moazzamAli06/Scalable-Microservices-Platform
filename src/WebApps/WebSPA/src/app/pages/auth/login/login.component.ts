import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { environment } from '@env/environment';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { AuthService, SessionSyncService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { ToastModule } from 'primeng/toast';
import { catchError, throwError } from 'rxjs';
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
    ToastModule,
    RouterModule,
  ],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  @Input() returnUrl!: string;
  loginForm: FormGroup;
  isAuthenticated$ = this._authService.isAuthenticated$;
  hidePassword = true;
  alertMessage = '';
  isLoading = false;
  alertType: 'success' | 'error' | 'warning' = 'success';

  constructor(
    private _fb: FormBuilder,
    private _router: Router,
    private _authService: AuthService,
    private activatedRoute: ActivatedRoute,
    private sessionSyncService: SessionSyncService,
    private signalrService: SignalrService,
  ) {
    const savedUser = JSON.parse(storage.getItem('rememberUser') as string);
    this.loginForm = this._fb.group({
      email: [savedUser ? savedUser.email : '', [Validators.required, Validators.email]],
      password: [savedUser ? savedUser.password : '', [Validators.required, Validators.maxLength(20)]],
      remember: [savedUser ? true : false],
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
    if (this.loginForm.value.remember) {
      storage.setItem('rememberUser', JSON.stringify(this.loginForm.value));
    } else {
      storage.removeItem('rememberUser');
    }
    this.isLoading = true;
    this._authService
      .login({ email: this.loginForm.value.email, password: this.loginForm.value.password })
      .pipe(
        catchError(error => {
          this.isLoading = false;
          return throwError(() => error); // Rethrow the error if needed
        }),
      )
      .subscribe({
        next: response => {
          if (response.succeeded) {
            storage.setItem('appSession', {
              accessToken: response?.data.accessToken,
              refreshToken: response?.data.refreshToken,
            });
            this.signalrService.startNetworkConnection();
            this.signalrService.startNotificationConnection();
            this._authService.isAuthenticated$.next(true);
            // const returnUrl = this.activatedRoute.snapshot.queryParams['returnUrl'];
            this.sessionSyncService.broadcastLogin();
            // Navigate in current tab
            if(environment.ALLOW_WEB) {
              this._router.navigate(['/']);
            }else{
              this._router.navigate(['/welcome']);
            }
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
        },
      });
  }
}
