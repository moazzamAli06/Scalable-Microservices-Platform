import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { countries } from '@lib/constants';
import { AssociatedUser, Company, UserProfile } from '@lib/interfaces';
import { AssociatedUserTypePipe, InvestmentPreferencePipe, InvestmentSizePipe, InvestmentStagePipe } from '@lib/pipes/associated-user-type.pipe';
import { CompanyService, ErrorHandlerService, UserService } from '@lib/services';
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
    private route: ActivatedRoute,
  ) {}

  ngOnInit(): void {
    this._currentUserProfile = storage.getUserInfo();
    this.route.paramMap.subscribe(params => {
      const companyId = params.get('id');
      if (companyId) {
        this.loadCompanyDetails(companyId, storage.getUserId());
      }
      this._userService.user$.subscribe(user => {
        this._currentUserProfile = user;
      });
    });
  }

  loadCompanyDetails(companyId: string, userId: string): void {
    this._companyService.getCompany(companyId, userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.company = this.processCompany(response.data);
          }
        },
        error: err => {
          console.error('Error fetching company details:', err);
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to load company details',
          });
        },
      });
  }

  private processCompany(company: Company): Company {
    const currentUserId = storage.getUserId();
    company.canEdit = company.associatedUsers?.some(
      (user: AssociatedUser) => (user.userId === company.ownerId && user.userId === currentUserId) || 
                               (user.userId === currentUserId && user.associatedUserType === 1)
    );
    company.associatedUsers = company.associatedUsers?.filter(
      (user: AssociatedUser) => user.userId !== company.ownerId && user.userId !== currentUserId
    );
    return company;
  }

  getCountryName(countryCode: string): string {
    const country = countries.find(c => c.code === countryCode);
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
    this._companyService.RemoveUserAssociationInCompany(storage.getUserId(), companyId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.data) {
            this._notificationService.showMessage({
              severity: 'success',
              summary: 'Success',
              detail: 'Successfully left the company',
            });
            this.company = null; // Clear company data or redirect as needed
          }
        },
        error: err => {
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: 'Failed to leave company',
          });
        },
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}