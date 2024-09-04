import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AlertComponent } from '@lib/components/shared/alert/alert.component';
import { AuthService } from '@lib/services';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { ThemeService } from '@lib/services/theme';
import { TranslateService } from '@ngx-translate/core';
import { LayoutHorizontalComponent } from './lib/components/layouts/layout-horizontal/layout-horizontal.component';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule, LayoutHorizontalComponent, AlertComponent],
  templateUrl: './app.component.html',
})
export class AppComponent implements OnInit {
  isAuthenticated$ = inject(AuthService).isAuthenticated$;
  alertMessage: string | null = null;
  alertType: 'success' | 'error' | 'warning' = 'success';

  constructor(private readonly _translateService: TranslateService, private _errorHanlder: ErrorHandlerService) {
    this._translateService.setDefaultLang('en');
  }
  private readonly _themeService = inject(ThemeService);

  ngOnInit(): void {
    this._themeService.init(); // Initialize theme
    this._errorHanlder.alert$.subscribe(alert => {
      if (alert) {
        this.alertMessage = alert.message;
        this.alertType = alert.type;
      }
    });
  }
}
