import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';
import { MemberCardComponent } from '@lib/components/shared/member-card/member-card.component';
import { countries } from '@lib/constants';
import { Company, UserProfile } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { CompanyService, ErrorHandlerService, UserService } from '@lib/services';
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
    RouterModule
  ],
  templateUrl: './company-detail.component.html',
  styleUrl: './company-detail.component.css',
})
export class CompanyDetailComponent implements OnInit, OnDestroy {
  private _userService = inject(UserService);
  private _companyService = inject(CompanyService);
  private _notificationService = inject(ErrorHandlerService);
  private route = inject(ActivatedRoute);

  _currentUserProfile: UserProfile | null = null;
  company: Company | null = null;
  commonUtils = common;
  private destroy$ = new Subject<void>();

  constructor(private translate: TranslateService, private router: Router) {}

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
          this._notificationService.showMessage({
            severity: 'error',
            summary: 'Error',
            detail: this.translate.instant('common.failedToLoadCompanyData'),
          });
        },
      });
  }

  private processCompany(company: Company): Company {
    const currentUserId = storage.getUserId();

    // Set canEdit: user is SuperAdmin or Admin
    company.canEdit = company.associatedUsers?.some(
      (u) =>
        u.userId === currentUserId &&
        (u.associatedUserType === 1 || u.associatedUserType === 2) // SuperAdmin=1, Admin=2
    ) ?? false;

    // Remove current user from member list (member-card handles display)
    // company.associatedUsers = company.associatedUsers?.filter(
    //   (u) => u.userId !== currentUserId
    // ) ?? [];
    company.associatedUsers = company.associatedUsers ?? [];
    return company;
  }

  getCountryName(countryCode: string): string {
    return countries.find((c) => c.code === countryCode)?.name ?? '';
  }

  onBackClick(): void {
      this.router.navigate(['/ecosystem']);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}