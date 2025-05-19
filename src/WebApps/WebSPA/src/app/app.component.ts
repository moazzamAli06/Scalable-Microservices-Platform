import { CommonModule } from '@angular/common';
import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router'; //added Router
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
  imports: [CommonModule, RouterModule, LayoutHorizontalComponent, ToastModule],
  templateUrl: './app.component.html',
})
export class AppComponent implements OnInit, OnDestroy {
  isAuthenticated$ = inject(AuthService).isAuthenticated$;
  alertMessage: string | null = null;
  alertType: 'success' | 'error' | 'warning' = 'success';
  destroy$ = new Subject<void>();
  currentRoute: string = ''; // To store current route

  constructor(
    private readonly _translateService: TranslateService,
    private authService: AuthService,
    private signalrService: SignalrService,
    private router: Router // Inject Router to track route changes
  ) {
    this._translateService.setDefaultLang('en');
    // Subscribe to router events to keep track of current route
    this.router.events.subscribe(() => {
      this.currentRoute = this.router.url;
    });
  }
  private readonly _themeService = inject(ThemeService);

  ngOnInit(): void {
    // this._themeService.init(); // Initialize theme
    this.authService.isAuthenticated$.pipe(takeUntil(this.destroy$)).subscribe(isAuthenticated => {
      if (isAuthenticated) {
        document.querySelector('body')?.classList.add('sticky-header');
      } else {
        document.querySelector('body')?.classList.remove('sticky-header');
      }
    });
    if (this.authService.isAuthenticated) {
      this.signalrService.startNetworkConnection();
      this.signalrService.startNotificationConnection();
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    // Stop the connections when the component is destroyed
    // if(this.authService.isAuthenticated){
    //   this.signalrService.stopNetworkConnection();
    //   this.signalrService.stopNotificationConnection();
    // }
  }
  /**
   * Checks if the current route is '/welcome'.
   * Used in template to avoid wrapping this route in layout.
   */
  isWelcomePage(): boolean {
    return this.currentRoute === '/welcome';
  }
}
