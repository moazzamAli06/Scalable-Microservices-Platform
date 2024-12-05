import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService, UserService } from '@lib/services';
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
export class NavbarComponent implements OnInit {
  private readonly _router = inject(Router);
  private readonly _authService = inject(AuthService);
  userService = inject(UserService);

  _userInfo: UserProfile | null = storage.getUserInfo();
  // userInfo: UserProfile;

  isDropdownOpen = false;
  isMobileMenuOpen = false;

  ngOnInit(): void {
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
    this._router.navigate(['/auth/login']);
  }

  toggleDropdown(): void {
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  toggleMobileMenu(): void {
    this.isMobileMenuOpen = !this.isMobileMenuOpen;
  }
}
