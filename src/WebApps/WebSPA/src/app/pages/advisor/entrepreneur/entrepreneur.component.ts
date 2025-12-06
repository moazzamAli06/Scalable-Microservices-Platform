import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { SearchBarComponent } from '@lib/components/shared/search-bar/search-bar.component';
import { SubscriptionType } from '@lib/enums/network.enum';
import { InvitePayload, NetworkItem, NetworkPayload } from '@lib/interfaces';
import { ErrorHandlerService, NetworkService, SignalrService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';

@Component({
  selector: 'app-entrepreneur',
  standalone: true,
  imports: [CommonModule, RouterModule, ScrollingModule, UserCardComponent, SearchBarComponent, TranslateModule],
  templateUrl: './entrepreneur.component.html',
  styleUrls: ['./entrepreneur.component.css'],
})
export class EntrepreneurComponent implements OnInit, OnDestroy {
  constructor(private _networkService: NetworkService,
    private _signalrService: SignalrService,
    private translate: TranslateService,
    private _errorHandler: ErrorHandlerService) {}

  btnLoadingState: Record<string, boolean> = {};
  isLoading = true;
  searchType = SubscriptionType.Premium;
  search = '';
  users: NetworkItem[] = [];
  currentPage = 1;
  hasMoreData = true;
  itemsPerPage = 12;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>();

  setTab(tab: SubscriptionType): void {
    this.searchType = tab;
    this.search = '';
    this.resetData();
    this.getNetworks();
    this.searchSubject.next('');
  }

  resetData(): void {
    this.users = [];
    this.currentPage = 1;
    this.hasMoreData = true;
  }

  ngOnInit(): void {
    this.getNetworks();
    this.searchSubject.next(this.search);

    this._signalrService.onNetworkEvent('UserIsOnline', (userId: string) => {
      const users = this.users;
      
      users.map(u => {
        if (userId === u.id) {
          u.status = 0;
        }
      });

      this.users = users;
      // Update your application state here
    });

    this._signalrService.onNetworkEvent('UserIsOffline', (userId: string) => {
      const users = this.users;
      this.users.map(u => {
        if (userId === u.id) {
          u.status = 2;
        }
      });
      this.users = users;
    });
  }

  private getPayload(): NetworkPayload {
    return {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      query: this.search,
      searchType: this.searchType,
      orderType: 0,
    };
  }

  getNetworks(): void {
    if (!this.hasMoreData) return;

    this.isLoading = true;
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(query => {
          this.search = query;
          return this._networkService.getAdvisorAssignedUsers(this.getPayload());
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          if (response.success) {
            if (this.currentPage === 1) {
              // If it's a new search, replace the existing users
              this.users = response.data.data;
            } else {
              // Otherwise, append for pagination
              this.users = [...this.users, ...response.data.data];
            }
            this.totalItems = response.data.totalRecords;
            this.hasMoreData = this.users.length < response.data.totalRecords; // Update based on API response
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.users = [];
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  onSearchInput(input: string): void {
    this.search = input.trim();
    this.searchSubject.next(this.search);
  }
  

  accept(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: true,
    };
    this._networkService
      .acceptInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.acceptSuccess') });
            this.getNetworks();
            this.searchSubject.next('');
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  reject(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: userId,
      receiverId: storage.getUserId(),
      isAccepted: false,
    };
    this._networkService
      .rejectInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.rejectSuccess') });
            this.users = this.users.map(u => (u.id === userId ? { ...u, status: 0 } : u));
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  sendInvite(userId: string): void {
    this.btnLoadingState[userId] = true;
    const payload: InvitePayload = {
      senderId: storage.getUserId(),
      receiverId: userId,
      isAccepted: false,
    };
    this._networkService
      .sendInvite(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response) {
            this._errorHandler.showMessage({ severity: 'success', summary: '', detail: this.translate.instant('common.inviteSuccess') });
            this.users = this.users.map(u => (u.id === userId ? { ...u, status: 2 } : u));
            this.btnLoadingState[userId] = false;
          }
        },
        error: err => {
          this.btnLoadingState[userId] = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  onScroll(): void {
    if (!this.isLoading && this.hasMoreData) {
      this.currentPage++;
      this.getNetworks();
      this.searchSubject.next('');
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
