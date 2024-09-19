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

@Component({
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule, ReactiveFormsModule, CardComponent, InputComponent, ButtonComponent, ViewToggleComponent],
  templateUrl: './edit-profile.component.html',
})
export class EditProfileComponent {
  @Input() username!: string;
  @Input() returnUrl!: string;
  profileForm: FormGroup;

  constructor(private _fb: FormBuilder, private _router: Router, private _authService: AuthService) {
    this.profileForm = this._fb.group({
      name: ['', [Validators.required, Validators.maxLength(50)]],
      position: ['', [Validators.maxLength(50)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.maxLength(20)]],
      remember: [false],
    });
  }
  onSubmit(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }
    console.log('Form Submitted', this.profileForm.value);
    this._authService.login();

    this._router.navigate([this.returnUrl ?? '/']);
  }
}
