/* eslint-disable @typescript-eslint/no-empty-function */
import { CommonModule } from '@angular/common';
import { Component, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { Interest } from '@lib/interfaces';
import { AuthService, SignalrService, UserService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { ToastModule } from 'primeng/toast';
import { Subject, takeUntil } from 'rxjs';
import { PlanType, User } from '../../../lib/interfaces/user.interface';
import { HeaderComponent } from '../header/header.component';
import { InterestsComponent } from '../interests/interests.component';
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
    InterestsComponent,
    ToastModule,
  ],
  templateUrl: './register.component.html',
})
export class RegisterComponent implements OnDestroy {
  signupForm: FormGroup;
  hidePassword = true;
  hideConfirmPassword = true;
  registrationCompleted = false;
  plan = '';
  planToDisplay = '';
  isValidPlan = true;
  isLoading = false;

  interests: Interest[] = [];
  selectedInterestIds: Set<string> = new Set<string>();
  selectedInterests: string[] = [];
  destroy$ = new Subject<void>();
  constructor(
    private _fb: FormBuilder,
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _authService: AuthService,
    private _userService: UserService,
    private signalrService: SignalrService,
  ) {
    this.signupForm = this._fb.group(
      {
        name: ['', [Validators.required, Validators.maxLength(50)]],
        email: ['', [Validators.required, formValidations.strictEmailValidator, Validators.maxLength(29)]],
        password: ['', [Validators.required, Validators.maxLength(20), formValidations.passwordValidator()]],
        confirmPassword: ['', Validators.required],
        terms: [false, Validators.requiredTrue],
      },
      { validators: formValidations.passwordMatchValidator },
    );
    this._activatedRoute.queryParams.subscribe(params => {
      this.plan = params['plan'];
      this.planToDisplay = this.plan[0].toUpperCase() + this.plan.slice(1);
    });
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
    if (
      ![
        'businesspartner',
        'promentum',
        'entrepreneur-free',
        'entrepreneur-essential',
        'entrepreneur-advanced',
        'entrepreneur-extensive',
        'investor',
        'advisor',
      ].includes(this.plan)
    ) {
      this.isValidPlan = false;
      return;
    }
    this.isLoading = true;
    const User: User = {
      name: this.signupForm.value.name,
      email: this.signupForm.value.email,
      password: this.signupForm.value.password,
      plan: this.plan as PlanType,
    };
    this._authService
      .register(User)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.succeeded) {
          // Store in localStorage for new registrations (users typically want to stay logged in)
          storage.setItem('appSession', {
            accessToken: response?.data.accessToken,
            refreshToken: response?.data.refreshToken,
          }, { api: 'LocalStorage' });

          this._authService.isAuthenticated$.next(true);
          this._userService.getUserProfileInfo(storage.getUserId()).subscribe(response => {
            if (response.success) {
              this.signalrService.startNetworkConnection();
              this.signalrService.startNotificationConnection();
              this.isLoading = false;
              this._router.navigate(['/']);
            }
          });
          /* this._authService.getInterests().subscribe(response => {
          if (response.data.length > 0) {
            this.interests = response.data.map(interest => ({ ...interest, imageUrl: 'https://picsum.photos/170' }));
            this.registrationCompleted = true;
          }
        }); */
        }
        this.isLoading = false;
      });
  }

  onSelectedInterests(interestsIds: string[]): void {
    this.selectedInterests = interestsIds;
    /* const index = this.selectedInterests.findIndex(x => x === interest.id);
    if (index === -1) {
      this.selectedInterests.push(interest.id);
    } else {
      this.selectedInterests.splice(index, 1);
    } */
  }

  onSubmitInterests(): void {
    this.isLoading = true;
    this._userService.saveUserInterests(storage.getUserId(), this.selectedInterests).subscribe({
      next: response => {
        if (response) {
          this._authService.isAuthenticated$.next(true);
          this._router.navigate(['/']);
        }
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  onSkip(): void {
    this._authService.isAuthenticated$.next(true);
    this._router.navigate(['/']);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
