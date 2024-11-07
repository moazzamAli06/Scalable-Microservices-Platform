import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { InterestsComponent } from '../../auth/interests/interests.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { Interest, UserProfileResponse } from '@lib/interfaces';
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
  data$!: Observable<UserProfileResponse & { interests: Interest[] }>;
  selectedInterestIds!: string[];
  constructor(private _authService: AuthService, private _userService: UserService) {}
  ngOnInit(): void {
    this.accountDetails();
    this.getSelectedInterests();
  }
  // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
  onOptionChange(selected: string) {
    this.viewOption = selected;
  }
  // https://picsum.photos/170
  accountDetails(): void {
    this.data$ = forkJoin({
      user: this._userService.getUserProfile(storage.getUserId()),
      interests: this._authService.getInterests().pipe(
        map(response =>
          response.data.map(interest => ({
            ...interest,
          })),
        ),
      ),
    }).pipe(
      map(({ user, interests }) => ({
        ...user,
        interests,
      })),
    );
  }

  getSelectedInterests(): void {
    this._userService.getUserInterests(storage.getUserId()).subscribe(response => {
      // if (response.data.length > 0) {
      this.selectedInterestIds = response.data.map(interest => interest.interestId);
      // }
    });
  }

  onSelectedInterests(interestsIds: string[]): void {
    this._userService.saveUserInterests(storage.getUserId(), interestsIds).subscribe(response => {
      if (response) {
        console.log('put interests response', response);
      }
    });
  }
}
