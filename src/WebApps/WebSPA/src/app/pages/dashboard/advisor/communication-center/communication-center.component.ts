import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { SearchType } from '@lib/enums/network.enum';
import { ConnectedUser, NetworkItem, NetworkPayload } from '@lib/interfaces';
import { NetworkService, ErrorHandlerService, MessagingService } from '@lib/services';
import { storage } from '@lib/utils';
import { Subject, debounceTime, distinctUntilChanged, switchMap, takeUntil } from 'rxjs';
import { UserChatComponent } from './user-chat/user-chat.component';
import { AdvisorChatboxComponent } from './advisor-chatbox/advisor-chatbox.component';

@Component({
  selector: 'app-communication-center',
  standalone: true,
  imports: [CommonModule, UserChatComponent, RouterModule, ScrollingModule, AdvisorChatboxComponent],
  templateUrl: './communication-center.component.html',
  styleUrl: './communication-center.component.css',
})
export class CommunicationCenterComponent {
  constructor(
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _messagingService: MessagingService,
  ) {}
  btnLoadingState: Record<string, boolean> = {}; // Track loading by user ID

  isLoading = true;
  searchType = SearchType.Connections;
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
          if (this.searchType === SearchType.Connections) {
            return this._networkService.getAdvisorEntrepreneurs(this.getPayload());
          } else {
            return this._networkService.getConnectedUserNetwork(this.getPayload());
          }
        }),
        takeUntil(this.destroy$), // Cleanup when the component is destroyed
      )
      .subscribe({
        next: response => {
          if (response.success) {
            if (this.currentPage === 1) {
              // If it's a new search, replace the existing users
              this.users = response.data.data as NetworkItem[];
            } else {
              // Otherwise, append for pagination
              this.users = [...this.users, ...response.data.data] as NetworkItem[];
            }
            this.totalItems = response.data.totalRecords;
            this.hasMoreData = this.users.length < response.data.totalRecords; // Update based on API response
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            if (response.data.data.length > 0) {
              this._messagingService.setActiveUser(response.data.data[0]);
            }
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.users = [];
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
    this.searchSubject.next(`${this.searchType}-${this.search}`);
  }

  onMessageSent(receiverId: string): void {
    const index = this.users.findIndex(user => user.id === receiverId);

    if (index !== -1) {
      const [receiver] = this.users.splice(index, 1);
      this.users = [receiver, ...this.users];

      setTimeout(() => {
        this.scrollToTop();
      }, 0);
    }
  }

  scrollToTop(): void {
    const viewport = document.querySelector('.viewport') as HTMLElement;
    if (viewport) {
      viewport.scrollTop = 0;
    }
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
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }

  // Method to capture input changes
  onSearchInput(event: Event): void {
    const input = (event.target as HTMLInputElement).value.trim();
    this.searchSubject.next(`${this.searchType}-${input}`); // Emit the search query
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
