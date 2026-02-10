import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';
import { MemberCardComponent } from '@lib/components/shared/member-card/member-card.component';
import { countries } from '@lib/constants';
import { Company, UserProfile, claimStatus } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { ClaimService, CompanyService, ErrorHandlerService, JoinRequestService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-company-detail',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    CompanyCardComponent,
    MemberCardComponent,
    ButtonComponent,
    RouterModule,
  ],
  templateUrl: './company-detail.component.html',
  styleUrl: './company-detail.component.css',
})
export class CompanyDetailComponent implements OnInit, OnDestroy {
  private _userService = inject(UserService);
  private _companyService = inject(CompanyService);
  private _claimService = inject(ClaimService);
  private _joinRequestService = inject(JoinRequestService);
  private _errorHandler = inject(ErrorHandlerService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private translate = inject(TranslateService);

  _currentUserProfile: UserProfile | null = null;
  company: Company | null = null;
  commonUtils = common;

  companyIdToLeave: string | null = null;
  showDeclineJoinRequestConfirmDialog = false;
  showDeclineClaimConfirmDialog = false;

  private destroy$ = new Subject<void>();

  claimLoading: Map<string, boolean> = new Map();
  joinLoading: Map<string, boolean> = new Map();

  ngOnInit(): void {
    this._currentUserProfile = storage.getUserInfo();

    this.route.paramMap.subscribe((params) => {
      const companyId = params.get('id');
      if (companyId) {
        this.loadCompanyDetails(companyId);
      }
    });

    this._userService.user$.subscribe((user) => {
      this._currentUserProfile = user;
    });
  }

  private loadCompanyDetails(companyId: string): void {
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
          const errorMessage =
            err.status === 404
              ? this.translate.instant('common.companyNotFound')
              : err.status === 500
              ? this.translate.instant('common.serverError')
              : this.translate.instant('common.failedToLoadCompanyData');
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: errorMessage,
          });
        },
      });
  }

  private processCompany(company: Company): Company {
    const currentUserId = storage.getUserId();

    company.canEdit =
      company.associatedUsers?.some(
        (u) => u.userId === currentUserId && (u.associatedUserType === 1 || u.associatedUserType === 2),
      ) ?? false;

    company.associatedUsers = company.associatedUsers ?? [];
    return company;
  }

  getCountryName(countryCode: string): string {
    return countries.find((c) => c.code === countryCode)?.name ?? '';
  }

  claimCompanyEvent(company: Company): void {
    this.claimCompanyInternal(company.id);
  }

  joinCompanyEvent(company: Company): void {
    this.joinCompany(company.id);
  }

  private claimCompanyInternal(companyId: string): void {
    this.claimLoading.set(companyId, true);
    this._companyService.claimCompany(companyId).subscribe({
      next: (response) => {
        if (response.success && this.company?.id === companyId) {
          this.company = {
            ...this.company,
            isCompanyAlreadyClaimedByUser: true,
          };
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('ecosystem.claimSuccess'),
          });
        } else if (!response.success) {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.claimError'),
          });
        }
        this.claimLoading.set(companyId, false);
      },
      error: () => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.claimCompanyError'),
        });
        this.claimLoading.set(companyId, false);
      },
    });
  }

  private joinCompany(companyId: string): void {
    this.joinLoading.set(companyId, true);
    const userId = storage.getUserId();
    this._companyService.joinRequestCompany(companyId, userId).subscribe({
      next: (response) => {
        if (response.success && this.company?.id === companyId) {
          this.company = {
            ...this.company,
            isPendingJoinRequestByUser: true,
            isUserAssociated: false,
          };
          this._errorHandler.showMessage({
            severity: 'success',
            summary: 'Success',
            detail: this.translate.instant('ecosystem.companyJoinSuccess'),
          });
        } else if (!response.success) {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.companyJoinError'),
          });
        }
        this.joinLoading.set(companyId, false);
      },
      error: () => {
        this._errorHandler.showMessage({
          severity: 'error',
          summary: 'Error',
          detail: this.translate.instant('ecosystem.companyJoinError'),
        });
        this.joinLoading.set(companyId, false);
      },
    });
  }

  declineCompanyJoinRequest(companyId: string): void {
    this._joinRequestService
      .updateJoinRequestStatus(companyId, storage.getUserId(), claimStatus.REJECTED)
      .subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.success && this.company?.id === companyId) {
            this.company = {
              ...this.company,
              isPendingJoinRequestByUser: false,
              isUserAssociated: false,
            };
            this._errorHandler.showMessage({
              severity: 'success',
              summary: 'Success',
              detail: this.translate.instant('ecosystem.companyJoinRequestDeclineSuccess'),
            });
          } else {
            this._errorHandler.showMessage({
              severity: 'error',
              summary: 'Error',
              detail: this.translate.instant('ecosystem.companyJoinError'),
            });
          }
        },
        error: () => {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.failedToLeave'),
          });
        },
      });
  }

  declineCompanyClaim(companyId: string): void {
    this._claimService
      .updateClaimStatus(companyId, storage.getUserId(), claimStatus.REJECTED)
      .subscribe({
        next: (response: ApiResponse<boolean>) => {
          if (response.success && this.company?.id === companyId) {
            this.company = {
              ...this.company,
              isCompanyAlreadyClaimedByUser: false,
            };
            this._errorHandler.showMessage({
              severity: 'success',
              summary: 'Success',
              detail: this.translate.instant('ecosystem.claimRequestDeclineSuccess'),
            });
          } else {
            this._errorHandler.showMessage({
              severity: 'error',
              summary: 'Error',
              detail: this.translate.instant('ecosystem.claimError'),
            });
          }
        },
        error: () => {
          this._errorHandler.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('ecosystem.failedToLeave'),
          });
        },
      });
  }

  handleDeclineJoinRequestConfirm(): void {
    this.showDeclineJoinRequestConfirmDialog = false;
    if (this.companyIdToLeave) {
      this.declineCompanyJoinRequest(this.companyIdToLeave);
    }
    this.companyIdToLeave = null;
  }

  handleDeclineClaimConfirm(): void {
    this.showDeclineClaimConfirmDialog = false;
    if (this.companyIdToLeave) {
      this.declineCompanyClaim(this.companyIdToLeave);
    }
    this.companyIdToLeave = null;
  }

  onBackClick(): void {
    this.router.navigate(['/ecosystem']);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}