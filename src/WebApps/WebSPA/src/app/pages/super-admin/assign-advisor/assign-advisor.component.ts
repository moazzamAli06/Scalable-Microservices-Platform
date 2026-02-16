import { CommonModule } from '@angular/common';
import { Component, HostListener, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ConfirmDialogComponent } from '@lib/components/shared/confirm-dialog/confirm-dialog.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import {
  AdminService,
  AdminUser,
  AdvisorOption,
} from '@lib/services/admin/admin.service';
import { ErrorHandlerService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

@Component({
  selector: 'app-assign-advisor',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonComponent,
    TranslateModule,
    CardComponent,
    RouterModule,
    PaginationComponent,
    SkeletonLoaderComponent,
    ConfirmDialogComponent,
  ],
  templateUrl: './assign-advisor.component.html',
  styleUrl: './assign-advisor.component.css',
})
export class AssignAdvisorComponent implements OnInit, OnDestroy {
  search = '';
  users: AdminUser[] = [];
  currentPage = 1;
  itemsPerPage = 18;
  totalItems = 0;
  totalPages = 0;
  isLoading = true;
  activeDropdown: string | null = null;
  showAssignPopup = false;
  showRevokeConfirm = false;
  selectedUser: AdminUser | null = null;
  advisors: AdvisorOption[] = [];
  selectedAdvisorId: string | null = null;
  assignLoading = false;
  revokeLoading = false;
  commonUtils = common;
  /** Map advisor id -> name for showing in the user list */
  advisorIdToName: Record<string, string> = {};

  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<{ query: string; pageNumber: number }>();

  constructor(
    private _adminService: AdminService,
    private _notificationService: ErrorHandlerService,
    public translate: TranslateService,
  ) {}

  ngOnInit(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => a.query === b.query && a.pageNumber === b.pageNumber),
        switchMap(({ query, pageNumber }) => {
          this.isLoading = true;
          return this._adminService.getUsers(query || null, pageNumber, this.itemsPerPage);
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: (res) => {
          if (res.success && res.data) {
            const raw = res.data as unknown as Record<string, unknown>;
            const list = raw['data'] ?? raw['Data'];
            this.users = Array.isArray(list)
              ? (list as Record<string, unknown>[]).map((u) => this.normalizeAdminUser(u))
              : [];
            this.totalItems = Number(raw['totalRecords'] ?? raw['TotalRecords'] ?? 0);
            this.currentPage = Number(raw['pageNumber'] ?? raw['PageNumber'] ?? 1);
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage) || 1;
          }
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
          this.users = [];
          this._notificationService.showMessage({
            severity: 'error',
            summary: '',
            detail: this.translate.instant('common.genericError'),
          });
        },
      });

    this.loadAdvisorsForNames();
    this.loadUsers();
  }

  private loadAdvisorsForNames(): void {
    this._adminService.getAdvisors().pipe(takeUntil(this.destroy$)).subscribe({
      next: (res) => {
        if (res.success && res.data && Array.isArray(res.data)) {
          this.advisorIdToName = (res.data as AdvisorOption[]).reduce((acc, a) => {
            acc[a.id] = a.name || a.email || '—';
            return acc;
          }, {} as Record<string, string>);
        }
      },
    });
  }

  loadUsers(): void {
    this.searchSubject.next({ query: this.search, pageNumber: this.currentPage });
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.loadUsers();
  }

  onSearch(): void {
    this.currentPage = 1;
    this.loadUsers();
  }

  onSearchInput(event: Event): void {
    this.search = (event.target as HTMLInputElement).value.trim();
    this.searchSubject.next({ query: this.search, pageNumber: this.currentPage });
  }

  toggleDropdown(id: string, event?: Event): void {
    if (event) event.stopPropagation();
    this.activeDropdown = this.activeDropdown === id ? null : id;
  }

  @HostListener('document:click', ['$event'])
  clickOutside(event: Event): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.dropdown-container') && this.activeDropdown) {
      this.activeDropdown = null;
    }
  }

  openAssignPopup(user: AdminUser): void {
    this.activeDropdown = null;
    this.selectedUser = user;
    this.selectedAdvisorId = null;
    this.showAssignPopup = true;
    this._adminService.getAdvisors().pipe(takeUntil(this.destroy$)).subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.advisors = Array.isArray(res.data) ? res.data : [];
        }
      },
      error: () => {
        this._notificationService.showMessage({
          severity: 'error',
          summary: '',
          detail: this.translate.instant('common.genericError'),
        });
      },
    });
  }

  closeAssignPopup(): void {
    this.showAssignPopup = false;
    this.selectedUser = null;
    this.selectedAdvisorId = null;
    this.advisors = [];
  }

  assignAdvisor(): void {
    if (!this.selectedUser || !this.selectedAdvisorId) return;
    this.assignLoading = true;
    this._adminService
      .assignAdvisor(this.selectedUser.id, this.selectedAdvisorId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (res) => {
          this.assignLoading = false;
          if (res.success && this.selectedUser && this.selectedAdvisorId) {
            this._notificationService.showMessage({
              severity: 'success',
              summary: '',
              detail: this.translate.instant('superAdmin.assignAdvisor.assignedSuccess'),
            });
            this.updateUserInList(this.selectedUser.id, { advisorId: this.selectedAdvisorId });
            this.closeAssignPopup();
            this.loadUsers();
          } else {
            this._notificationService.showMessage({
              severity: 'error',
              summary: '',
              detail: res.message || this.translate.instant('common.genericError'),
            });
          }
        },
        error: () => {
          this.assignLoading = false;
          this._notificationService.showMessage({
            severity: 'error',
            summary: '',
            detail: this.translate.instant('common.genericError'),
          });
        },
      });
  }

  openRevokeConfirm(user: AdminUser): void {
    this.activeDropdown = null;
    this.selectedUser = user;
    this.showRevokeConfirm = true;
  }

  closeRevokeConfirm(): void {
    this.showRevokeConfirm = false;
    this.selectedUser = null;
  }

  confirmRevoke(): void {
    if (!this.selectedUser) return;
    this.revokeLoading = true;
    this._adminService
      .revokeAdvisor(this.selectedUser.id)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (res) => {
          this.revokeLoading = false;
          if (res.success && this.selectedUser) {
            this._notificationService.showMessage({
              severity: 'success',
              summary: '',
              detail: this.translate.instant('superAdmin.assignAdvisor.revokedSuccess'),
            });
            this.updateUserInList(this.selectedUser.id, { advisorId: null });
            this.closeRevokeConfirm();
            this.loadUsers();
          } else {
            this._notificationService.showMessage({
              severity: 'error',
              summary: '',
              detail: res.message || this.translate.instant('common.genericError'),
            });
          }
        },
        error: () => {
          this.revokeLoading = false;
          this._notificationService.showMessage({
            severity: 'error',
            summary: '',
            detail: this.translate.instant('common.genericError'),
          });
        },
      });
  }

  getAvatarUrl(user: AdminUser): string {
    return user.imageUrl || this.commonUtils.getAvatarUrl(user.name || user.email);
  }

  getAdvisorName(advisorId: string | null): string {
    if (!advisorId) return '';
    return this.advisorIdToName[advisorId] ?? '—';
  }

  private normalizeAdminUser(u: Record<string, unknown>): AdminUser {
    const id = u['id'] ?? u['Id'];
    const advisorId = u['advisorId'] ?? u['AdvisorId'];
    const imageUrl = u['imageUrl'] ?? u['ImageUrl'];
    return {
      id: id == null ? '' : String(id),
      name: String(u['name'] ?? u['Name'] ?? ''),
      email: String(u['email'] ?? u['Email'] ?? ''),
      advisorId: advisorId == null ? null : String(advisorId),
      imageUrl: imageUrl == null ? null : String(imageUrl),
    };
  }

  /** Updates a user in the local list for instant UI update, then refetch keeps data in sync. */
  private updateUserInList(userId: string, patch: Partial<AdminUser>): void {
    const index = this.users.findIndex(u => u.id === userId);
    if (index !== -1) {
      this.users = [
        ...this.users.slice(0, index),
        { ...this.users[index], ...patch },
        ...this.users.slice(index + 1),
      ];
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
