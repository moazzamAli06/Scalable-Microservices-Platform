import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '@env/environment';
import { ChatboxtabComponent, FooterComponent, NavbarComponent, NetworktabComponent } from '@lib/components';
import { UserRole } from '@lib/enums/user-role.enum';
import { storage } from '@lib/utils';

@Component({
  selector: 'app-layout-horizontal',
  standalone: true,
  imports: [CommonModule, NavbarComponent, FooterComponent, NetworktabComponent, ChatboxtabComponent],
  templateUrl: './layout-horizontal.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LayoutHorizontalComponent {
  isWebAllowed = environment.ALLOW_WEB
  userRoles = UserRole;
  userRole = storage.getUserRole();
  constructor(private router: Router) {}

  get isNotHomePage(): boolean {
    return this.router.url !== '/';
  }
}
