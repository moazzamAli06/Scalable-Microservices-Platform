import { CommonModule } from '@angular/common';
import { Component, HostListener, Input, OnDestroy, OnInit } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { CanDeactivateGuard } from '@lib/guards';
import { UserProfile } from '@lib/interfaces';
import { AuthService, ErrorHandlerService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';

// URL Validator without modifying input field
export const formValidations = {
  urlValidator(): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
      const value = control.value;

      // Allow empty URLs (optional fields)
      if (!value) {
        return null;
      }

      // Trim the input
      const inputValue = value.trim();

      // Regular expression to validate URLs (with or without protocol, supports complex paths)
      const urlPattern = /^((https?:\/\/)?(www\.)?[\da-z.-]+\.[a-z]{2,6}(\/[\w\d\-._~:/?#[\]@!$&'()*+,;=]*)?)$/i;

      // Check if the input or normalized URL is valid
      const normalizedUrl = inputValue.match(/^https?:\/\//i) ? inputValue : `https://${inputValue}`;
      if (!urlPattern.test(inputValue) && !urlPattern.test(normalizedUrl)) {
        return { invalidUrl: { value: control.value } };
      }

      // Do not update the form control's value (keep user's input as-is)
      return null;
    };
  },
};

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
    ConfirmDialogComponent,
    SkeletonLoaderComponent,
  ],
  templateUrl: './edit-profile.component.html',
})
export class EditProfileComponent implements OnInit, OnDestroy, CanDeactivateGuard {
  commonUtils = common;
  @Input() returnUrl!: string;
  profileForm: FormGroup;
  isFormDirty = false;
  showUnsavedChangesDialog = false;
  showDeleteUserConfirmDialog = false;
  isCropperVisible = false;
  isLoading = false;
  isLoaded = false;
  sensitiveFields = SensitiveProfileFields;
  userData: UserProfile | null = null;
  businessCompanyId!: string;
  holdingCompanyId!: string;
  imageChangedEvent: any = null;
  userProfileImage: any = null;
  private destroy$ = new Subject<void>();

  constructor(
    private _fb: FormBuilder,
    private router: Router,
    private _authService: AuthService,
    private _userService: UserService,
    private _notificationService: ErrorHandlerService,
    private translate: TranslateService
  ) {
    this.profileForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required, Validators.maxLength(25)]],
      linkedInUrl: ['', formValidations.urlValidator()],
      facebookUrl: ['', formValidations.urlValidator()],
      instaUrl: ['', formValidations.urlValidator()],
      twitterUrl: ['', formValidations.urlValidator()],
      bio: ['', Validators.maxLength(500)],
    });
  }

  ngOnInit(): void {
    this.isLoaded = false;
    this.setFormValues();
    this.setupFormChangeTracking();
  }

  setFormValues(): void {
    this.isLoaded = false;
    this._userService
      .getUserProfileInfo(storage.getUserId(), true)
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        if (user) {
          this.profileForm.patchValue(
            {
              ...user.data,
            },
            { emitEvent: false },
          ); // Prevent form control events
          this.userData = user.data;
          this.userProfileImage = user.data.imageUrl ?? '';
          this.businessCompanyId = user.data.businessCompanyId ?? '';
          this.holdingCompanyId = user.data.holdingCompanyId ?? '';
        }
        this.isLoaded = true;
      });
  }

  onSubmit(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    // Normalize URLs before submission
    const formValue = { ...this.profileForm.value };
    const urlFields = ['linkedInUrl', 'facebookUrl', 'instaUrl', 'twitterUrl'];

    urlFields.forEach(field => {
      if (formValue[field] && !formValue[field].match(/^https?:\/\//i)) {
        formValue[field] = `https://${formValue[field]}`;
      }
    });

    // Update phone number as per existing logic
    const phone = formValue.phoneNumber;
    formValue.phoneNumber = `${phone}`; // Adjust based on phone number requirements

    this.isLoading = true;
    this._userService
      .updateProfile(storage.getUserId(), formValue)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.genericSuccess') });
            this.isFormDirty = false;
            this.profileForm.markAsPristine();
            this.router.navigate(['/settings/account']);
          } else {
            this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
          }
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
        }
      });
  }

  onSelectedOption(event: { option: number; for: number }): void {
    this._userService
      .updateProfileFieldVisibility(storage.getUserId(), event.for, event.option)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.genericSuccess') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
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

  handleCroppedFile(file: File, base64Image: string): void {
    if (file) {
      this._userService
        .updateProfileWithImage(storage.getUserId(), file)
        .pipe(takeUntil(this.destroy$))
        .subscribe(response => {
          if (response.success) {
            this.userProfileImage = response.data;
            this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageCropSuccess') });
          } else {
            this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageCropError') });
          }
        });
    }
    this.isCropperVisible = false; // Close the cropper after handling the file
  }

  removeProfileImage(): void {
    this._userService
      .removeProfileImage(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this.userProfileImage = null;
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.imageRemoveSuccess') });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.imageRemoveError') });
        }
      });
  }

  private setupFormChangeTracking(): void {
    this.profileForm.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        this.isFormDirty = this.profileForm.dirty;
      });
  }

  canDeactivate(): boolean {
    if (this.isFormDirty) {
      this.showUnsavedChangesDialog = true;
      return false;
    }
    return true;
  }
  @HostListener('window:beforeunload', ['$event'])
  beforeUnloadHandler(event: BeforeUnloadEvent): void {
    if (this.isFormDirty) {
      //this.showUnsavedChangesDialog = true;
      event.preventDefault();
      //event.returnValue = '';
    }
  }
  onUnsavedChangesConfirm(): void {
    //this.showUnsavedChangesDialog = false;
    //this.onSubmit();
    this.showUnsavedChangesDialog = false;
    this.isFormDirty = false;
    this.router.navigate(['/settings/account']);
    //this.businessForm.reset();
    // Allow navigation to proceed
    //window.history.back();
  }

  onUnsavedChangesDiscard(): void {
    this.showUnsavedChangesDialog = false;
    //this.isFormDirty = false;
    //this.businessForm.reset();
    // Allow navigation to proceed
    //window.history.back();
  }

  onBackClick(): void {
    if (this.isFormDirty) {
      this.showUnsavedChangesDialog = true;
    } else {
      this.router.navigate(['/settings/account']);
    }
  }

  deleteUserConfirmation(): void {
    this.showDeleteUserConfirmDialog = true;
  }

  handleDeleteUserConfirm(): void {
    this.showDeleteUserConfirmDialog = false;
    this.deleteUser();
  }

  handleDeleteUserCancel(): void {
    this.showDeleteUserConfirmDialog = false;
  }

  deleteUser(): void {
    this.isLoading = true;
    this._userService.deleteUser(storage.getUserId()).subscribe({
      next: (response) => {
        if (response.success) {
          // this._notificationService.showMessage({
          //   severity: 'success',
          //   summary: 'Success',
          //   detail: 'setting.account.deleteUserSuccess',
          // });
          // Logout and redirect to login
          //storage.clearStorage();
          this.isLoading = false;
          this._authService.isAuthenticated$.next(false);
          this._userService.userSubject.next(null);
          this._authService.logout();
          this.router.navigate(['/auth/login']);
        } else {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: 'setting.account.deleteUserError',
          });
        }

      },
      error: err => {
        this._notificationService.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: 'setting.account.deleteUserError',
        });
        this.isLoading = false;
      },
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}