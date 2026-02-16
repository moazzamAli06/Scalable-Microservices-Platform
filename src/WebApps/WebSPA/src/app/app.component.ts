import { CommonModule } from '@angular/common';
import {
  Component,
  HostListener,
  inject,
  OnDestroy,
  OnInit,
} from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { environment } from '@env/environment';
import { AuthService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { ThemeService } from '@lib/services/theme';
import { TranslateService } from '@ngx-translate/core';
import { ToastModule } from 'primeng/toast';
import { Subject, takeUntil } from 'rxjs';
import { LayoutHorizontalComponent } from './lib/components/layouts/layout-horizontal/layout-horizontal.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LayoutHorizontalComponent,
    ToastModule,
  ],
  templateUrl: './app.component.html',
})
export class AppComponent implements OnInit, OnDestroy {
  isAuthenticated$ = inject(AuthService).isAuthenticated$;
  alertMessage: string | null = null;
  alertType: 'success' | 'error' | 'warning' = 'success';
  destroy$ = new Subject<void>();

  private readonly REDIRECT_WIDTH = 992;
  private readonly PLAY_STORE_URL = 'https://promentum-pro-flutter-app-58nou.ondigitalocean.app/';
  private isRedirected = false;

  constructor(
    private readonly _translateService: TranslateService,
    private authService: AuthService,
    private signalrService: SignalrService,
    private router: Router
  ) {
    this._translateService.setDefaultLang('en');
  }

  private readonly _themeService = inject(ThemeService);

  ngOnInit(): void {
    // Check screen size on load
    this.checkScreenWidth();

    if (environment.ALLOW_WEB) {
      this.authService.isAuthenticated$
        .pipe(takeUntil(this.destroy$))
        .subscribe(isAuthenticated => {
          if (isAuthenticated) {
            document.body.classList.add('sticky-header');
          } else {
            document.body.classList.remove('sticky-header');
          }
        });

      if (this.authService.isAuthenticated) {
        this.signalrService.startNetworkConnection();
        this.signalrService.startNotificationConnection();
      }
    }
  }

  // Listen to screen resize
  @HostListener('window:resize')
  onResize(): void {
    this.checkScreenWidth();
  }

  private isLoginRelatedPage(): boolean {
  const path = window.location.pathname;
  return path.startsWith('/auth/login') || path === '/auth/login?returnUrl=';
}

  private checkScreenWidth(): void {
    if (!environment.ALLOW_WEB) return;
    if (this.isLoginRelatedPage()) return;

    const width = window.innerWidth;

    if (width <= this.REDIRECT_WIDTH) {
      if (!this.isRedirected) {
        this.isRedirected = true;
        window.location.href = this.PLAY_STORE_URL;
      }
    } else {
      this.isRedirected = false;
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
