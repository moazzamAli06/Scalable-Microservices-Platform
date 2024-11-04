import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '@lib/services';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { TranslateModule } from '@ngx-translate/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { formValidations } from '@lib/utils';
import { ImgCropperComponent } from '@lib/components/shared/image-cropper/image-cropper.component';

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
export class EditProfileComponent {
  @Input() returnUrl!: string;
  profileForm: FormGroup;
  isCropperVisible = false;
  imageChangedEvent: any = null;

  constructor(private _fb: FormBuilder, private _router: Router, private _authService: AuthService) {
    this.profileForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required, Validators.maxLength(10)]],
      countryCode: ['+45'],
      linkedIn: ['', formValidations.urlValidator()],
      facebook: ['', formValidations.urlValidator()],
      instagram: ['', formValidations.urlValidator()],
      twitter: ['', formValidations.urlValidator()],
      about: ['', Validators.maxLength(150)],
    });
  }
  onSubmit(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    const countryCode = this.profileForm.get('countryCode')?.value;
    const phone = this.profileForm.get('phone')?.value;

    // Update the phone value in the form
    this.profileForm = this._fb.group({
      ...this.profileForm.controls,
      phone: `${countryCode} ${phone}`,
    });
    this.profileForm.removeControl('countryCode');
    console.log('Form Submitted', this.profileForm.value);
    // this._router.navigate([this.returnUrl ?? '/']);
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
    console.log('Cropped file:', file);
    // Handle the cropped file (e.g., upload or display it)
    this.isCropperVisible = false; // Close the cropper after handling the file
  }
}
