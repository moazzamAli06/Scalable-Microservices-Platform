import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  OnInit,
  OnDestroy,
  HostListener,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { UserProfile } from '@lib/interfaces';
import { AuthService, MessagingService, UserService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { LogoComponent } from '../logo/logo.component';
import { storage } from '@lib/utils';
import { NotificationComponent } from '../notification/notification.component';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, LogoComponent, NotificationComponent],
  templateUrl: './navbar.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
  styles: [
    `
      .notification-tab {
        width: 100%;
      }

      .tab-header h3 {
        margin: 0;
      }

      .tab-options span {
        font-size: 14px;
        font-weight: 500;
        cursor: pointer;
      }

      .tab-options span.active {
        color: black;
        font-weight: bold;
      }

      .notification-item {
        display: flex;
        gap: 16px;
        border-bottom: 1px solid #f0f0f0;
        padding: 8px 0;
      }

      .notification-item:last-child {
        border-bottom: none;
      }

      .notification-item img {
        flex-shrink: 0;
        width: 48px;
        height: 48px;
        border-radius: 50%;
        object-fit: cover;
      }

      .notification-item p {
        margin: 0;
        font-size: 14px;
        line-height: 1.4;
      }

      .notification-item small {
        font-size: 12px;
        color: #888;
      }

      .notification-item button {
        padding: 4px 12px;
        font-size: 12px;
        cursor: pointer;
        border: none;
        border-radius: 4px;
      }

      .notification-item button:hover {
        opacity: 0.9;
      }

      .notification-item button.bg-green-500 {
        background-color: #38a169;
        color: white;
      }

      .notification-item button.bg-red-500 {
        background-color: #e53e3e;
        color: white;
      }
    `,
  ],
})
export class NavbarComponent implements OnInit, OnDestroy {
  userService = inject(UserService);
  @ViewChild('dropdownMenu') dropdownMenu!: ElementRef;
  constructor(
    private signalrService: SignalrService,
    private _router: Router,
    private _authService: AuthService,
    private _userService: UserService,
    private _messagingService: MessagingService,
  ) {}

  _userInfo: UserProfile | null = storage.getUserInfo();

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
    this._messagingService.setChatWindowState();
    this.signalrService.stopNetworkConnection();
    this.signalrService.stopNotificationConnection();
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
