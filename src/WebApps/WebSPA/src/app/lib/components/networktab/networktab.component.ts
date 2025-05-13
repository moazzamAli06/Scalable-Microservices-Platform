import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
import { SearchType } from '@lib/enums/network.enum';
import { ConnectedUser, NetworkPayload, UserProfile } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService, SignalrService, UserService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';
import { SearchBarComponent } from '../shared/search-bar/search-bar.component';

@Component({
  selector: 'app-networktab',
  standalone: true,
  imports: [CommonModule, SearchBarComponent, ScrollingModule],
  templateUrl: './networktab.component.html',
  styleUrl: './networktab.component.css',
})
export class NetworktabComponent implements OnInit {
  searchType: SearchType = SearchType.Connections;
  isCollapsed = true;
  commonUtils = common;
  hasMoreData = true
  search = '';
  isLoading = true;
  currentPage = 1;
  itemsPerPage = 12;
  unreadCount = 0;
  totalItems = 0; // For example, set the total items count from an API
  userService = inject(UserService);
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  private destroy$ = new Subject<void>();
  searchSubject = new Subject<string>(); // Emits search terms
  users: ConnectedUser[] = [];
  userId: string = storage.getUserId();
  _userInfo: UserProfile | null = storage.getUserInfo();

  constructor(
    private _messagingService: MessagingService,
    private _networkService: NetworkService,
    private _signalrService: SignalrService,
    private _errorHandler: ErrorHandlerService,
    private cdr: ChangeDetectorRef, // Inject ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.checkUserStatus();
    this.listenToNewMessage();
    // Subscribe to user data
    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });
    // Handle search input with debounce
    this.searchSubject
      .pipe(
        debounceTime(300), // Wait for 300ms of inactivity
        distinctUntilChanged(), // Emit only if the search term changes
        switchMap(searchTerm => {
          this.search = searchTerm; // Update the search query
          this.isLoading = true;
          this.cdr.detectChanges();
          return this.fetchUsers(); // Fetch users based on the updated query
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          if (response.success) {
            if (this.currentPage === 1) {
              this.users = response.data.data;
            } else {
              this.users = [...this.users, ...response.data.data];
            }
            this.users = response.data.data;
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.unreadCount = response.data.unreadCount;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.isLoading = false;
            this.hasMoreData = this.users.length < response.data.totalRecords;
            this.cdr.detectChanges();
          }
        },
        error: err => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });

    // Initial API call
    this.fetchUsers()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => this.handleApiResponse(response),
        error: err => this.handleApiError(err),
      });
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

  listenToNewMessage(): void {
    this._signalrService.onNetworkEvent('ReceiveMessage', message => {
      if (message) {
        this.searchSubject.next(this.search);
      }
    });
  }

  checkUserStatus(): void {
    this._signalrService.onNetworkEvent('UserIsOnline', (userId: string) => {
      this.users.map(u => {
        if (userId === u.id) {
          u.status = 0;
          this.cdr.detectChanges();
        }
      });
    });

    this._signalrService.onNetworkEvent('UserIsOffline', (userId: string) => {
      this.users.map(u => {
        if (userId === u.id) {
          u.status = 2;
          this.cdr.detectChanges();
        }
      });
    });
  }

  // Emits search input to the Subject
  onSearchInput(input: string): void {
    this.currentPage = 1; // Reset current page to 1 on new search
    this.searchSubject.next(input.trim());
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
  onScroll(): void {
    const viewport = document.querySelector('.viewport-network') as HTMLElement;
    const scrollThreshold = 85;
    const { scrollTop, scrollHeight, clientHeight } = viewport;

    if (
      scrollHeight - scrollTop <= clientHeight + scrollThreshold &&
      !this.isLoading &&
      this.hasMoreData
    ) {
      this.currentPage++;
      this.loadMoreData();
      // this.searchSubject.next(this.search);
      this.fetchUsers()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => this.handleApiResponse(response),
        error: err => this.handleApiError(err),
      });
    }
  }

  // Fetch users based on current search and pagination
  // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
  private fetchUsers() {  
    const payload: NetworkPayload = {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      query: this.search,
      searchType: null,
      orderType: null,
    };
    return this._networkService.getConnectedUserNetwork(payload);
  }

  // Handle successful API response
  private handleApiResponse(response: any): void {
    if (response.success) {
      // this.users = response.data.data;
      if (this.currentPage === 1) {
        this.users = response.data.data;
      } else {
        this.users = [...this.users, ...response.data.data];
      }
      this.totalItems = response.data.totalRecords;
      this.currentPage = response.data.pageNumber;
      this.unreadCount = response.data.unreadCount;
      this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
      this.isLoading = false;
      this.hasMoreData = this.users.length < response.data.totalRecords;
      this.cdr.detectChanges();
    }
  }

  // Handle API error
  private handleApiError(err: any): void {
    this.isLoading = false;
    this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
  }
  openChat(user: ConnectedUser): void {
    this.users.map(u => {
      if (user.id === u.id && u?.unreadMessageCount > 0) {
        this.unreadCount = this.unreadCount - u?.unreadMessageCount;
        u.unreadMessageCount = 0;
      }
    });
    this._messagingService.setActiveUser(user);
  }

  toggleCollapse(): void {
    this.isCollapsed = !this.isCollapsed;
  }

  closeMessaging(): void {
    console.log('Messaging closed');
  }
}
