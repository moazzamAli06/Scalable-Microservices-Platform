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
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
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
  @ViewChild('dropdownMenu') dropdownMenu!: ElementRef;
  constructor(
    private signalrService: SignalrService,
    private _router: Router,
    private _authService: AuthService,
    private _userService: UserService,
    private sessionSyncService: SessionSyncService,
    private _messagingService: MessagingService,
  ) {}
  
  _userInfo: UserProfile | null = null;

  isDropdownOpen = false;
  isMobileMenuOpen = false;
  ngOnInit(): void {
    // Start the connections when the component initializes
    // this.signalrService.startNetworkConnection();
    // this.signalrService.startNotificationConnection();
    
    // Listen to events from the Notification Hub
    this.signalrService.onNotificationEvent('ReceiveNotification', (notification: string) => {
      console.log('Notification Hub:', notification);
    });

    // Subscribe to user data
    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });

    // Fetch user info if it's not already loaded
    if (!this._userInfo) {
      this.userService.getUserProfileInfo(storage.getUserId()).subscribe();
    }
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
    // Stop the connections when the component is destroyed
    //this.signalrService.stopNetworkConnection();
    //this.signalrService.stopNotificationConnection();
  }
}
