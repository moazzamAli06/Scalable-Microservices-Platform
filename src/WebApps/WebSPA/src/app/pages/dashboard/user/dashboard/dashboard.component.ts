import { Component } from '@angular/core';
import { UserRole } from '@lib/enums/user-role.enum';
import { storage } from '@lib/utils';
import { EntrepreneurComponent } from '@pages/advisor/entrepreneur/entrepreneur.component';
import { NewAssignedUserComponent } from '@pages/advisor/new-assigned-user/new-assigned-user.component';
import { CommunicationCenterComponent } from '../../advisor/communication-center/communication-center.component';
import { AdvisorComponent } from '../advisor/advisor.component';
import { CommunityComponent } from '../community/community.component';
import { ResourcesComponent } from '../resources/resources.component';
import { UserProfileComponent } from '../user-profile/user-profile.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    ResourcesComponent,
    CommunityComponent,
    UserProfileComponent,
    AdvisorComponent,
    CommunicationCenterComponent,
    NewAssignedUserComponent,
    EntrepreneurComponent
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
