import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { countries } from '@lib/constants';
import { AssociatedUser, Company, UserProfile } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import {
  AssociatedUserTypePipe,
  InvestmentPreferencePipe,
  InvestmentSizePipe,
  InvestmentStagePipe,
} from '@lib/pipes/associated-user-type.pipe';
import {
  CompanyService,
  ErrorHandlerService,
  UserService,
} from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-company-detail',
  standalone: true,
  imports: [
    CommonModule,
    CardComponent,
    RouterModule,
    ConfirmDialogComponent,
    TranslateModule,
    AssociatedUserTypePipe,
    InvestmentPreferencePipe,
    InvestmentSizePipe,
    InvestmentStagePipe,
  ],
  templateUrl: './company-detail.component.html',
})
export class CompanyDetailComponent implements OnInit, OnDestroy {
  userService = inject(UserService);
  _currentUserProfile: UserProfile | null = null;
  company: Company | null = null;
  isPublicProfile = false;
  showConfirmDialog = false;
  companyIdToLeave: string | null = null;
  commonUtils = common;
  private destroy$ = new Subject<void>();

  constructor(
    private _userService: UserService,
    private _companyService: CompanyService,
    private _notificationService: ErrorHandlerService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this._currentUserProfile = storage.getUserInfo();
    this.route.paramMap.subscribe((params) => {
      const companyId = params.get('id');
      if (companyId) {
        this.loadCompanyDetails(companyId, storage.getUserId());
      }
      this._userService.user$.subscribe((user) => {
        this._currentUserProfile = user;
      });
    });
  }

  loadCompanyDetails(companyId: string, userId: string): void {
    this._companyService
      .getCompanyDetails(companyId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response: ApiResponse<Company>) => {
          if (response.success) {
            this.company = this.processCompany(response.data);
          }
        },
        error: (err: HttpErrorResponse) => {
          console.error('Error fetching company details:', err);
          let errorMessage = 'Failed to load company details';
          if (err.status === 404) {
            errorMessage = 'Company not found';
          } else if (err.status === 500) {
            errorMessage = 'Server error, please try again later';
          }
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: errorMessage,
          });
        },
      });
  }

  private processCompany(company: Company): Company {
    const currentUserId = storage.getUserId();
    company.canEdit = company.associatedUsers?.some(
      (user: AssociatedUser) =>
        (user.userId === company.ownerId && user.userId === currentUserId) ||
        (user.userId === currentUserId && user.associatedUserType === 1)
    );
    company.associatedUsers = company.associatedUsers?.filter(
      (user: AssociatedUser) =>
        user.userId !== company.ownerId && user.userId !== currentUserId
    );
    return company;
  }

  getCountryName(countryCode: string): string {
    const country = countries.find((c) => c.code === countryCode);
    return country ? country.name : '';
  }

  openLeaveConfirmation(event: Event, companyId: string): void {
    event.preventDefault();
    this.companyIdToLeave = companyId;
    this.showConfirmDialog = true;
  }

  handleLeaveConfirm(): void {
    if (this.companyIdToLeave) {
      this.leaveCompany(this.companyIdToLeave);
    }
    this.showConfirmDialog = false;
    this.companyIdToLeave = null;
  }

  handleDialogCancel(): void {
    this.showConfirmDialog = false;
    this.companyIdToLeave = null;
  }

  leaveCompany(companyId: string): void {
    this._companyService
      .RemoveUserAssociationInCompany(storage.getUserId(), companyId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.success) {
            this._notificationService.showMessage({
              severity: 'success',
              summary: 'Success',
              detail:
                response.message || 'Successfully left the company',
            });
            this.company = null;
          }
        },
        error: (err: HttpErrorResponse) => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: err.error?.message || 'Failed to leave company',
          });
        },
      });
  }

  /** ✅ Fixed helper method — avoids JIT binding error **/
  getCurrentUserType(): number | null {
    if (!this.company || !this._currentUserProfile) return null;
    const user = this.company.associatedUsers?.find(
      (u) => u.userId === this._currentUserProfile?.id
    );
    return user ? user.associatedUserType : null;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
