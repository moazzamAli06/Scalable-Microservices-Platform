import { CommonModule } from '@angular/common';
import { Component, Input, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@lib/services';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  @Input() returnUrl!: string;

  private readonly _router = inject(Router);
  private readonly _authService = inject(AuthService);

  login(): void {
    this._authService.login();

    this._router.navigate([this.returnUrl ?? '/']);
  }
}
