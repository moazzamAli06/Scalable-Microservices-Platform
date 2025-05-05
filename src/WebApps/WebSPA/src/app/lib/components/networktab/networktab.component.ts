import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { ErrorHandlerService, UserService } from '@lib/services';
import { debounceTime, distinctUntilChanged, Subject, switchMap, takeUntil } from 'rxjs';
import { storage, common } from '@lib/utils';
import { NetworkPayload, UserProfile } from '@lib/interfaces';
import { ConnectedUser } from '@lib/interfaces';
import { NetworkService } from '@lib/services';
import { SignalrService } from '@lib/services';
import { SearchBarComponent } from '../shared/search-bar/search-bar.component';

@Component({
  selector: 'app-networktab',
  standalone: true,
  imports: [CommonModule, SearchBarComponent],
  templateUrl: './networktab.component.html',
  styleUrl: './networktab.component.css',
})
export class NetworktabComponent implements OnInit {
  isCollapsed = true;
  commonUtils = common;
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
            this.users = response.data.data;
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.unreadCount = response.data.unreadCount;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.isLoading = false;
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
    this.searchSubject.next(input);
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
      this.users = response.data.data;
      this.totalItems = response.data.totalRecords;
      this.currentPage = response.data.pageNumber;
      this.unreadCount = response.data.unreadCount;
      this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
      this.isLoading = false;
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
