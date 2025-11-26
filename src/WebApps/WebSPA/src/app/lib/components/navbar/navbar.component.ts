import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  HostListener,
  inject,
  OnDestroy,
  OnInit,
  ViewChild,
} from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { UserProfile } from '@lib/interfaces';
import { AuthService, MessagingService, SessionSyncService, UserService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { AppLang, LangService } from '@lib/services/language';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { LogoComponent } from '../logo/logo.component';
import { NotificationComponent } from '../notification/notification.component';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, LogoComponent, NotificationComponent, TranslateModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NavbarComponent implements OnInit, OnDestroy {
  userService = inject(UserService);
  commonUtils = common;
  role: string = storage.getUserRole();
  isSuperAdmin: boolean = this.role === 'Promentum';
  isActive = true;
  activeLanguage: AppLang = 'en'; // Initialize with default value

  @ViewChild('dropdownMenu') dropdownMenu!: ElementRef;
  private destroy$ = new Subject<void>();

  constructor(
    private signalrService: SignalrService,
    private _router: Router,
    private _authService: AuthService,
    private _userService: UserService,
    private sessionSyncService: SessionSyncService,
    private _messagingService: MessagingService,
    private langService: LangService,
    private translate: TranslateService
  ) {}
  
  _userInfo: UserProfile | null = null;
  isDropdownOpen = false;
  isMobileMenuOpen = false;

  ngOnInit(): void {
    // Initialize language with fallback to 'en' if null
    const initialLang = this.langService.currentLang || 'en';
    this.activeLanguage = initialLang;
    this.translate.use(initialLang);

    // Subscribe to language changes
    this.langService.currentLang$
      .pipe(takeUntil(this.destroy$))
      .subscribe(lang => {
        if (lang) {
          this.activeLanguage = lang;
          this.translate.use(lang);
        }
      });

    this.signalrService.onNotificationEvent('ReceiveNotification', (notification: string) => {
      //console.log('Notification Hub:', notification);
    });

    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });

    if (!this._userInfo) {
      this.userService.getUserProfileInfo(storage.getUserId()).subscribe();
    }
  }

  switchLanguage(lang: AppLang): void {
    this.langService.setLang(lang);
  }

  onClickSignOut(): void {
    this._authService.isAuthenticated$.next(false);
    this._userService.userSubject.next(null);
    this._userInfo = null;
    this._messagingService.setChatWindowState();
    this.signalrService.stopNetworkConnection();
    this.signalrService.stopNotificationConnection();
    this.sessionSyncService.broadcastLogout();
    this._authService.logout();
    this._router.navigate(['/auth/login']);
  }

  toggleDropdown(): void {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event): void {
    if ((this.isDropdownOpen || this.isMobileMenuOpen) && !this.dropdownMenu.nativeElement.contains(event.target)) {
      this.isMobileMenuOpen = false;
      this.isDropdownOpen = false;
    }
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscapePress(event: KeyboardEvent): void {
    this.isMobileMenuOpen = false;
    this.isDropdownOpen = false;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}