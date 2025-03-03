/* eslint-disable @typescript-eslint/no-empty-function */
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { AuthService, UserService } from '@lib/services';
import { formValidations, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { PlanType, User } from '../../../lib/interfaces/user.interface';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';
import { Interest } from '@lib/interfaces';
import { InterestsComponent } from '../interests/interests.component';
import { MessagesModule } from 'primeng/messages';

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
    MessagesModule,
  ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  signupForm: FormGroup;
  hidePassword = true;
  hideConfirmPassword = true;
  registrationCompleted = false;
  plan = '';
  isValidPlan = true;

  interests: Interest[] = [];
  selectedInterestIds: Set<string> = new Set<string>();
  selectedInterests: string[] = [];

  constructor(
    private _fb: FormBuilder,
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _authService: AuthService,
    private _userService: UserService,
  ) {
    this.signupForm = this._fb.group(
      {
        name: ['', [Validators.required, Validators.maxLength(50)]],
        company: ['', [Validators.maxLength(50)]],
        email: ['', [Validators.required, formValidations.strictEmailValidator]],
        password: ['', [Validators.required, Validators.maxLength(20), formValidations.passwordValidator()]],
        confirmPassword: ['', Validators.required],
        terms: [false, Validators.requiredTrue],
      },
      { validators: formValidations.passwordMatchValidator },
    );
    this._activatedRoute.queryParams.subscribe(params => {
      this.plan = params['plan'];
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
        'BusinessPartner',
        'Promentum',
        'Entrepreneur-free',
        'Entrepreneur-Essential',
        'Entrepreneur-Advanced',
        'Entrepreneur-Extensive',
        'Investor',
        'Advisor',
        'advisor',
      ].includes(this.plan)
    ) {
      this.isValidPlan = false;
      return;
    }
    const User: User = {
      name: this.signupForm.value.name,
      email: this.signupForm.value.email,
      password: this.signupForm.value.password,
      plan: this.plan as PlanType,
    };
    this._authService.register(User).subscribe(response => {
      if (response.succeeded) {
        storage.setItem('appSession', {
          accessToken: response?.data.accessToken,
          refreshToken: response?.data.refreshToken,
        });
        this._authService.isAuthenticated$.next(true);
        this._router.navigate(['/']);
        /* this._authService.getInterests().subscribe(response => {
          if (response.data.length > 0) {
            this.interests = response.data.map(interest => ({ ...interest, imageUrl: 'https://picsum.photos/170' }));
            this.registrationCompleted = true;
          }
        }); */
      }
    });
  }

  onSelectedInterests(interestsIds: string[]): void {
    console.log('interestsIds', interestsIds);
    this.selectedInterests = interestsIds;
    /* const index = this.selectedInterests.findIndex(x => x === interest.id);
    if (index === -1) {
      this.selectedInterests.push(interest.id);
    } else {
      this.selectedInterests.splice(index, 1);
    } */
  }

  onSubmitInterests(): void {
    this._userService.saveUserInterests(storage.getUserId(), this.selectedInterests).subscribe(response => {
      if (response) {
        this._authService.isAuthenticated$.next(true);
        this._router.navigate(['/']);
      }
    });
  }

  onSkip(): void {
    this._authService.isAuthenticated$.next(true);
    this._router.navigate(['/']);
  }
}
