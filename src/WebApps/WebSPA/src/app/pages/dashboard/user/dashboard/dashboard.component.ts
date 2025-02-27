import { Component, OnDestroy, OnInit } from '@angular/core';
import { UserRole } from '@lib/enums/user-role.enum';
import { storage } from '@lib/utils';
import { EntrepreneurComponent } from '@pages/advisor/entrepreneur/entrepreneur.component';
import { NewAssignedUserComponent } from '@pages/advisor/new-assigned-user/new-assigned-user.component';
import { CommunicationCenterComponent } from '../../advisor/communication-center/communication-center.component';
import { AdvisorComponent } from '../advisor/advisor.component';
import { CommunityComponent } from '../community/community.component';
import { ResourcesComponent } from '../resources/resources.component';
import { UserProfileComponent } from '../user-profile/user-profile.component';
import { NetworkService } from '@lib/services';
import { Subject, takeUntil } from 'rxjs';
import { NetworkItem } from '@lib/interfaces';
import { CommunicationCenterComponent } from '@pages/dashboard/advisor/communication-center/communication-center.component';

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
    EntrepreneurComponent,
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent implements OnInit, OnDestroy {
  userRole = storage.getUserRole();
  userRoles = UserRole;
  userProfiles: NetworkItem[] = [];
  destroy$ = new Subject<void>();
  constructor(private _networkService: NetworkService) {
    console.log(storage.getUserRole());
  }

  ngOnInit(): void {
    this.getUnconnectedUsers();
    console.log(this.userRole);
  }

  getUnconnectedUsers(): void {
    this._networkService
      .getUnconnectedUserNetwork({
        userId: storage.getUserId(),
        pageNumber: 1,
        pageSize: 2,
        query: '',
      })
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          console.log(response.data);
          this.userProfiles = response.data as unknown as NetworkItem[];
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
