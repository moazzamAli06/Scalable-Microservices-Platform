import { Component } from '@angular/core';
import { AdvisorComponent } from '../advisor/advisor.component';
import { CommunityComponent } from '../community/community.component';
import { ResourcesComponent } from '../resources/resources.component';
import { UserProfileComponent } from '../user-profile/user-profile.component';
import { storage } from '@lib/utils';
import { UserRole } from '@lib/enums/user-role.enum';
import { CommunicationCenterComponent } from '../../advisor/communication-center/communication-center.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    ResourcesComponent,
    CommunityComponent,
    AdvisorComponent,
    UserProfileComponent,
    CommunicationCenterComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent {
  userRole = storage.getUserRole();
  userRoles = UserRole;
  constructor() {
    console.log(storage.getUserRole());
  }
}
