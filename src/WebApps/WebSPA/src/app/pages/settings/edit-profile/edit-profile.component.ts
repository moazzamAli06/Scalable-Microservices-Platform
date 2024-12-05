import { CommonModule } from '@angular/common';
import { Component, Input, OnInit, OnDestroy } from '@angular/core';
import { RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ErrorHandlerService, UserService } from '@lib/services';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { TranslateModule } from '@ngx-translate/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { formValidations, storage } from '@lib/utils';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { distinctUntilChanged, Observable, Subject, takeUntil } from 'rxjs';
import { UserProfileResponse } from '@lib/interfaces';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    RouterModule,
    ReactiveFormsModule,
    CardComponent,
    InputComponent,
    ButtonComponent,
    ViewToggleComponent,
    ImgCropperComponent,
  ],
  templateUrl: './edit-profile.component.html',
})
export class EditProfileComponent implements OnInit, OnDestroy {
  @Input() returnUrl!: string;
  profileForm: FormGroup;
  isCropperVisible = false;
  user$!: Observable<UserProfileResponse>;
  businessCompanyId: any;
  holdingCompanyId: any;
  imageChangedEvent: any = null;
  userProfileImage: any = null;
  private formSubmit$ = new Subject<void>();
  // private subscriptions: Subscription = new Subscription();
  private destroy$ = new Subject<void>();

  constructor(
    private _fb: FormBuilder,
    private _userService: UserService,
    private _notificationService: ErrorHandlerService,
  ) {
    this.profileForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(50)]],
      headline: ['', [Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required, Validators.maxLength(10)]],
      countryCode: ['+45'],
      linkedInUrl: ['', formValidations.urlValidator()],
      facebookUrl: ['', formValidations.urlValidator()],
      instaUrl: ['', formValidations.urlValidator()],
      twitterUrl: ['', formValidations.urlValidator()],
      bio: ['', Validators.maxLength(150)],
    });
  }

  ngOnInit(): void {
    this.setFormValues();
  }

  setFormValues(): void {
    this._userService
      .getUserProfileInfo(storage.getUserId())
      .pipe(distinctUntilChanged(), takeUntil(this.destroy$))
      .subscribe(user => {
        if (user) {
          this.profileForm.patchValue(
            {
              ...user.data,
              phoneNumber: user.data.phoneNumber ? user.data.phoneNumber.replace('undefined ', '').split(' ')[1] : null,
              countryCode: user.data.phoneNumber ? user.data.phoneNumber.replace('undefined ', '').split(' ')[0] : null,
            },
            { emitEvent: false },
          ); // Prevent form control events
          this.userProfileImage = user.data.imageUrl ?? '';
          this.businessCompanyId = user.data.businessCompanyId ?? '';
        }
      });
  }

  onSubmit(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    const countryCode = this.profileForm.get('countryCode')?.value;
    const phone = this.profileForm.get('phoneNumber')?.value;

    // Update the phone value in the form
    this.profileForm = this._fb.group({
      ...this.profileForm.controls,
      phoneNumber: `${countryCode} ${phone}`,
    });
    this.profileForm.removeControl('countryCode');
    this._userService
      .updateProfile(storage.getUserId(), this.profileForm.value)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  onSelectedOption(event: { option: string; for: string }): void {
    console.log('Selected option:', event);
  }

  openImageCropper(): void {
    this.isCropperVisible = true;
  }

  handleFileChangeEvent(event: any): void {
    this.imageChangedEvent = event;
    this.openImageCropper();
  }

  handleCroppedFile(file: File): void {
    if (file) {
      this._userService
        .updateProfileWithImage(storage.getUserId(), file)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.userProfileImage = response.data;
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
          } else {
            this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
          }
        });
    }
    // Handle the cropped file (e.g., upload or display it)
    this.isCropperVisible = false; // Close the cropper after handling the file
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
