import { CommonModule } from '@angular/common';
import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router'; //added Router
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
  imports: [CommonModule, RouterModule, LayoutHorizontalComponent, ToastModule],
  templateUrl: './app.component.html',
})
export class AppComponent implements OnInit, OnDestroy {
  isAuthenticated$ = inject(AuthService).isAuthenticated$;
  alertMessage: string | null = null;
  alertType: 'success' | 'error' | 'warning' = 'success';
  destroy$ = new Subject<void>();


  constructor(
    private readonly _translateService: TranslateService,
    private authService: AuthService,
    private signalrService: SignalrService,
    private router: Router // Inject Router to track route changes
  ) {
    this._translateService.setDefaultLang('en');
  }
  private readonly _themeService = inject(ThemeService);

  ngOnInit(): void {
    if(environment.ALLOW_WEB){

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
}
