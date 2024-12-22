import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit, OnDestroy } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService, UserService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { LogoComponent } from '../logo/logo.component';
import { storage } from '@lib/utils';
import { UserProfile } from '@lib/interfaces';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule, LogoComponent],
  templateUrl: './navbar.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NavbarComponent implements OnInit, OnDestroy {
  private readonly _router = inject(Router);
  private readonly _authService = inject(AuthService);
  userService = inject(UserService);

  constructor(private signalrService: SignalrService) {}


  _userInfo: UserProfile | null = storage.getUserInfo();
  // userInfo: UserProfile;

  isDropdownOpen = false;
  isMobileMenuOpen = false;

  ngOnInit(): void {

    // Start the connections when the component initializes
    // this.signalrService.startNetworkConnection();
    // this.signalrService.startNotificationConnection();

    // Listen to events from the Network Hub
    this.signalrService.onNetworkEvent('ReceiveMessage', (message: string) => {
      console.log('Network Hub Message:', message);
    });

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
    this._authService.logout();
    this.signalrService.stopNetworkConnection();
    this.signalrService.stopNotificationConnection();
    this._router.navigate(['/auth/login']);
  }

  toggleDropdown(): void {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
  }

  ngOnDestroy(): void {
    // Stop the connections when the component is destroyed
    // this.signalrService.stopNetworkConnection();
    // this.signalrService.stopNotificationConnection();
  }
}
