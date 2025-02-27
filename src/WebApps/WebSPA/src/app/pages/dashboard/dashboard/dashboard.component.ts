import { Component } from '@angular/core';
import { AdvisorComponent } from "../../advisor/advisor/advisor.component";
import { AdvisorTabComponent } from '../advisor-tab/advisor-tab.component';
import { CommunityComponent } from '../community/community.component';
import { ResourcesComponent } from "../resources/resources.component";
import { UserProfileComponent } from '../user-profile/user-profile.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [ResourcesComponent, CommunityComponent, UserProfileComponent, AdvisorTabComponent, AdvisorComponent],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {

}
