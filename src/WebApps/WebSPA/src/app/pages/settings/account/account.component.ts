import { CommonModule } from '@angular/common';
import { Component, OnInit, OnDestroy } from '@angular/core';
import { InterestsComponent } from '../../auth/interests/interests.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';
import { UserProfile, Interest, UserProfileData } from '@lib/interfaces';
import { ErrorHandlerService, UserService } from '@lib/services';
import { storage } from '@lib/utils';
import { Observable, Subject, takeUntil } from 'rxjs';
import { RouterModule } from '@angular/router';
import { countries } from '@lib/constants';
import { SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';

@Component({
  standalone: true,
  imports: [
    CommonModule,
    InterestsComponent,
    CardComponent,
    ViewToggleComponent,
    RouterModule,
    SkeletonLoaderComponent,
  ],
  templateUrl: './account.component.html',
})
export class AccountComponent implements OnInit, OnDestroy {
  isProfileLoaded = false;
  sensitiveProfileFields = SensitiveProfileFields;
  editBusinessProfileUrl = '/settings/add-business/';
  editHoldingProfileUrl = '/settings/add-holding/';
  data$!: Observable<UserProfile & { userInterests: string[]; availableInterests: Interest[] }>;
  selectedInterestIds: string[] = []; // Tracks selected interest IDs
  userProfileData: UserProfileData | null = null;
  private destroy$ = new Subject<void>();

  constructor(private _userService: UserService, private _notificationService: ErrorHandlerService) {}

  ngOnInit(): void {
    this.accountDetails();
  }
  accountDetails(): void {
    this._userService
      .getUserProfile(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.userProfileData = response.data;
            if (response.data?.businessCompany)
              this.editBusinessProfileUrl = '/settings/edit-business/'.concat(response.data?.businessCompany?.id);
            if (response.data?.holdingCompany)
              this.editHoldingProfileUrl = '/settings/edit-holding/'.concat(response.data?.holdingCompany?.id);
            this.getSelectedInterests();
            this.isProfileLoaded = true;
          }
        },
        error: err => {
          console.error('Error fetching user profile:', err);
        },
      });
  }

  getSelectedInterests(): void {
    this.selectedInterestIds = this.userProfileData
      ? this.userProfileData.userInterests.map(userInterest => userInterest.interestId)
      : [];
  }

  onSelectedInterests(interestsIds: string[]): void {
    this._userService
      .saveUserInterests(storage.getUserId(), interestsIds)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  getCountryName(countryCode: string): string {
    const country = countries.find(c => c.code === countryCode);
    return country ? country.name : '';
  }

  onSelectedOption(event: { option: number; for: number }): void {
    this._userService
      .updateProfileFieldVisibility(storage.getUserId(), event.for, event.option)
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          this._notificationService.showMessage({ severity: 'success', summary: '', detail: response.message });
        } else {
          this._notificationService.showMessage({ severity: 'error', summary: '', detail: response.message });
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
