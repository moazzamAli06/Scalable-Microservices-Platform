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
  
  
  _userInfo : UserProfile = storage.getUserInfo();

  isDropdownOpen = false;
  isMobileMenuOpen = false;

  constructor(private userService: UserService) {
  }

  ngOnInit(): void{
    if(!storage.getUserInfo()){
      this.userService
      .getUserProfileInfo(storage.getUserId())
      .subscribe(response => {
        if (response.success) {
          storage.setItem('userInfo', response.data);
          this._userInfo = response.data;
        }
      });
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
