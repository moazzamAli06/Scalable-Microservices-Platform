import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { SearchBarComponent } from '@lib/components/shared/search-bar/search-bar.component';
import { SearchType } from '@lib/enums/network.enum';
import { InvitePayload, NetworkItem, NetworkPayload } from '@lib/interfaces';
import { ErrorHandlerService, NetworkService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';
import { UserCardComponent } from './user-card/user-card.component';

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [
    CommonModule,
    UserCardComponent,
    RouterModule,
    ScrollingModule,
    ButtonComponent,
    SearchBarComponent,
    TranslateModule,
  ],
  templateUrl: './community.component.html',
  styleUrls: ['./community.component.css'],
})
export class CommunityComponent implements OnInit, OnDestroy {
  constructor(private _networkService: NetworkService, private _errorHandler: ErrorHandlerService, private translate: TranslateService) {}
  btnLoadingState: Record<string, boolean> = {}; // Track loading by user ID

  isLoading = true;
  searchType: SearchType = SearchType.Connections;
  search = '';
  users: NetworkItem[] = [];
  currentPage = 1;
  hasMoreData = true;
  itemsPerPage = 12;
  totalItems = 0; // For example, set the total items count from an API
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  private destroy$ = new Subject<void>();
  private searchSubject = new Subject<string>(); // Subject for search input

  setTab(tab: SearchType): void {
    this.searchType = tab;
    this.search = '';
    this.resetData();
    this.isLoading = true;
    this.searchSubject.next(`${this.searchType}-${this.search}`);
  }

  resetData(): void {
    this.users = [];
    this.currentPage = 1;
    this.hasMoreData = true;
  }

  ngOnInit(): void {
    if (!this.hasMoreData) return;

    this.isLoading = true;
    this.searchSubject
      .pipe(
        debounceTime(300), // Wait for 300ms after the user stops typing
        distinctUntilChanged(), // Only emit if the value has changed
        switchMap(query => {
          this.search = query.split('-')[1] || '';
          return this._networkService.getNetwork(this.getPayload());
        }),
        takeUntil(this.destroy$), // Cleanup when the component is destroyed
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
    this.searchSubject.next(`${this.searchType}-${this.search}`);
  }

  // Helper to create payload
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

  loadMoreData(): void {
    if (!this.hasMoreData) return;

    this.isLoading = true;
    this._networkService
      .getNetwork(this.getPayload())
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.users = [...this.users, ...response.data.data];
            this.hasMoreData = this.users.length < response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });
  }

  onSearchInput(input: string): void {
    this.search = input.trim();
    this.searchSubject.next(`${this.searchType}-${this.search}`);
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
            this.resetData();
            this.loadMoreData();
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
            this.users.map(u => {
              if (userId === u.id) {
                u.status = 0;
              }
            });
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
            this.users.map(u => {
              if (userId === u.id) {
                u.status = 2;
              }
            });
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
    const viewport = document.querySelector('.viewport') as HTMLElement;
    const scrollThreshold = 85; // Trigger when 85px from bottom
    const scrollTop = viewport.scrollTop;
    const scrollHeight = viewport.scrollHeight;
    const clientHeight = viewport.clientHeight;

    // Trigger only when scrolling down and near the bottom
    if (scrollHeight - scrollTop <= clientHeight + scrollThreshold && !this.isLoading && this.hasMoreData) {
      this.currentPage++;
      this.loadMoreData();
    }
  }
  goToOtherTab(): void {
    this.setTab(SearchType.Community); // 0 = Other (Community)
  }
  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
