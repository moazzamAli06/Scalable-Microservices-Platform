import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { UserRole } from '@lib/enums/user-role.enum';
import { storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-logo',
  standalone: true,
  imports: [CommonModule, RouterModule, TranslateModule],
  templateUrl: './logo.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LogoComponent {
  userRoles = UserRole;
  userRole = storage.getUserRole();

}
