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
import { formValidations, storage, common } from '@lib/utils';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { distinctUntilChanged, Subject, takeUntil } from 'rxjs';
import { UserProfile } from '@lib/interfaces';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';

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
  commonUtils = common;
  @Input() returnUrl!: string;
  profileForm: FormGroup;
  isCropperVisible = false;
  sensitiveFields = SensitiveProfileFields;
  userData: UserProfile | null = null;
  businessCompanyId!: string;
  holdingCompanyId!: string;
  imageChangedEvent: any = null;
  userProfileImage: any = null;
  private destroy$ = new Subject<void>();

  constructor(
    private _fb: FormBuilder,
    private _userService: UserService,
    private _notificationService: ErrorHandlerService,
  ) {
    this.profileForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(50)]],
      // headline: ['', [Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required, Validators.maxLength(13)]],
      // countryCode: ['+45'],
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
          console.log(user.data.phoneNumber);

          this.profileForm.patchValue(
            {
              ...user.data,
              // phoneNumber: user.data.phoneNumber ? user.data.phoneNumber.replace('undefined ', '').split(' ')[1] : null,
              /* countryCode: user.data.phoneNumber
                ? user.data.phoneNumber.replace('undefined ', '').split(' ')[0]
                : '+45', */
            },
            { emitEvent: false },
          ); // Prevent form control events
          this.userData = user.data;
          this.userProfileImage = user.data.imageUrl ?? '';
          this.businessCompanyId = user.data.businessCompanyId ?? '';
          this.holdingCompanyId = user.data.holdingCompanyId ?? '';
        }
      });
  }

  onSubmit(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    // const countryCode = this.profileForm.get('countryCode')?.value;
    const phone = this.profileForm.get('phoneNumber')?.value;

    // Update the phone value in the form
    this.profileForm = this._fb.group({
      ...this.profileForm.controls,
      phoneNumber: `${phone}`,
    });
    // this.profileForm.removeControl('countryCode');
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

  onSelectedOption(event: { option: number; for: number }): void {
    this._userService
      .updateProfileFieldVisibility(storage.getUserId(), event.for, event.option)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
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

  removeProfileImage(): void {
    this._userService
      .removeProfileImage(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this.userProfileImage = null;
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
