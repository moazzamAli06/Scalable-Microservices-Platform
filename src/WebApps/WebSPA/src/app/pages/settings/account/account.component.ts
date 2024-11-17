import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { InterestsComponent } from '../../auth/interests/interests.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { UserProfile, UserInterest, Interest, UserProfileData } from '@lib/interfaces';
import { AuthService, UserService } from '@lib/services';
import { storage } from '@lib/utils';
import { forkJoin, map, Observable } from 'rxjs';
@Component({
  standalone: true,
  imports: [CommonModule, InterestsComponent, CardComponent, ViewToggleComponent],
  templateUrl: './account.component.html',
})
export class AccountComponent implements OnInit {
  viewOption = 'Myself';
  editBusinessProfileUrl: string = '/settings/edit-business/';
  editHoldingProfileUrl: string = '/settings/edit-holding/';  
  data$!: Observable<UserProfile & { userInterests: string[]; availableInterests: Interest[] }>;
  selectedInterestIds: string[] = []; // Tracks selected interest IDs
  userProfileData: UserProfileData | null = null;

  constructor(private _authService: AuthService, private _userService: UserService) {}

  ngOnInit(): void {
    this.accountDetails();
  }
  // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
  onOptionChange(selected: string) {
    this.viewOption = selected;
  }
  // https://picsum.photos/170
  accountDetails(): void {
    this._userService.getUserProfile(storage.getUserId()).subscribe({
      next: (response) => {
        if (response.success) {
          this.userProfileData = response.data;
          if(response.data?.businessCompany)
            this.editBusinessProfileUrl = this.editBusinessProfileUrl.concat(response.data?.businessCompany?.id);
          if(response.data?.holdingCompany)
            this.editHoldingProfileUrl = this.editBusinessProfileUrl.concat(response.data?.holdingCompany?.id);
          this.getSelectedInterests();
        }
      },
      error: (err) => {
        console.error('Error fetching user profile:', err);
      }
    });
  }

  getSelectedInterests(): void {
    this.selectedInterestIds = this.userProfileData ? this.userProfileData.userInterests.map(userInterest => userInterest.interestId) : [];
    // this._userService.getUserInterests(storage.getUserId()).subscribe(response => {
    //   // if (response.data.length > 0) {
    //   this.selectedInterestIds = response.data.map(interest => interest.interestId);
    //   // }
    // });
  }

  onSelectedInterests(interestsIds: string[]): void {
    this._userService.saveUserInterests(storage.getUserId(), interestsIds).subscribe(response => {
      if (response) {
        console.log('put interests response', response);
      }
    });
  }
}
