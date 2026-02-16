import { ScrollingModule } from '@angular/cdk/scrolling';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { SearchBarComponent } from '@lib/components/shared/search-bar/search-bar.component';
import { SearchType } from '@lib/enums/network.enum';
import { NetworkItem } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, NetworkService, SignalrService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, Subject, debounceTime, distinctUntilChanged, switchMap, takeUntil } from 'rxjs';
import { AdvisorChatboxComponent } from './advisor-chatbox/advisor-chatbox.component';
import { UserChatComponent } from './user-chat/user-chat.component';

type TabData = {
  users: NetworkItem[];
  currentPage: number;
  hasMoreData: boolean;
  totalItems: number;
  totalPages: number;
  search: string;
};

@Component({
  selector: 'app-communication-center',
  standalone: true,
  imports: [
    CommonModule,
    UserChatComponent,
    RouterModule,
    ScrollingModule,
    AdvisorChatboxComponent,
    SearchBarComponent,
    TranslateModule
  ],
  templateUrl: './communication-center.component.html',
  styleUrl: './communication-center.component.css',
})
export class CommunicationCenterComponent {
  constructor(
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
    private _messagingService: MessagingService,
    private _signalrService: SignalrService,
    private cdr: ChangeDetectorRef,
    private translate: TranslateService
  ) {}

  btnLoadingState: Record<string, boolean> = {}; // Track loading by user ID
  isLoading = false;
  search: string = '';
  searchType: SearchType = SearchType.Connections; // Match default type
  private destroy$ = new Subject<void>();
  private searchSubject = new BehaviorSubject<{ type: SearchType; search: string }>({
    type: SearchType.Connections,
    search: '',
  });

  tabData: {
    [SearchType.Connections]: TabData;
    [SearchType.Community]: TabData;
    [SearchType.Entrepreneur]: TabData;
  } = {
    [SearchType.Connections]: {
      users: [],
      currentPage: 1,
      hasMoreData: true,
      totalItems: 0,
      totalPages: 0,
      search: '',
    },
    [SearchType.Community]: { users: [], currentPage: 1, hasMoreData: true, totalItems: 0, totalPages: 0, search: '' },
    [SearchType.Entrepreneur]: {
      users: [],
      currentPage: 1,
      hasMoreData: true,
      totalItems: 0,
      totalPages: 0,
      search: '',
    },
  };

  // Convenience getter for active tab state
  get activeTabState() {
    return this.tabData[this.searchType];
  }

  setTab(tab: SearchType): void {
    this.searchType = tab;
    const state = this.tabData[tab];

    // Only fetch data if it's the first time switching to a tab
    if (!state.users.length) {
      this.fetchData(tab, true);
    } else {
      if (state.users.length > 0) {
        this._messagingService.setActiveUser(state.users[0]);
      }
    }
  }

  ngOnInit(): void {
    this.checkUserStatus();
    this.listenToNewMessage();
    // Initial load for both tabs
    this.fetchData(SearchType.Connections, true);
    this.fetchData(SearchType.Community, true);

    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        switchMap(({ search }) => {
          const state = this.tabData[this.searchType];
          state.search = search;

          const payload = this.getPayload(state);

          // Switch the API call based on the current tab type
          if (this.searchType === SearchType.Connections) {
            return this._networkService.getAdvisorEntrepreneurs(payload);
          } else {
            return this._networkService.getConnectedUserNetwork(payload);
          }
        }),
        takeUntil(this.destroy$),
      )
      .subscribe({
        next: response => {
          const state = this.tabData[this.searchType];

          if (response.success) {
            const data = response.data.data as NetworkItem[];

            if (state.currentPage === 1) {
              state.users = data;
            } else {
              state.users = [...state.users, ...data];
            }

            state.totalItems = response.data.totalRecords;
            state.hasMoreData = state.users.length < response.data.totalRecords;
            state.currentPage = response.data.pageNumber;
            state.totalPages = Math.ceil(state.totalItems / 12);
            if (state.users.length > 0 && state.currentPage === 1) {
              // this._messagingService.getActiveUser().subscribe(user => {
              // if (this.tabData[this.searchType].users.length > 0) {
              this._messagingService.setActiveUser(data[0]);
              // }
              // });
            } else if (state.users.length === 0 && state.currentPage === 1) {
              this._messagingService.setActiveUser(null);
            }
          }
          this.isLoading = false;
        },
        error: err => {
          this.isLoading = false;
          this.tabData[this.searchType].users = [];
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: this.translate.instant('common.genericError') });
        },
      });

    this._messagingService.switchAdvisorTab$.pipe(takeUntil(this.destroy$)).subscribe(isChanged => {
      if (isChanged) {
        this.setTab(1);
      }
    });
  }

  listenToNewMessage(): void {
    this._signalrService.onNetworkEvent('ReceiveMessage', message => {
      if (message) {
        this.searchSubject.next({ type: this.searchType, search: this.activeTabState.search });
      }
    });
  }

  checkUserStatus(): void {
    this._signalrService.onNetworkEvent('UserIsOnline', (userId: string) => {
      Object.keys(SearchType)
        .filter(key => !isNaN(Number(key)))
        .map(key => Number(key))
        .forEach((val: SearchType) => {
          this.updateUserStatus(userId, 0, val);
        });
    });

    this._signalrService.onNetworkEvent('UserIsOffline', (userId: string) => {
      Object.keys(SearchType)
        .filter(key => !isNaN(Number(key)))
        .map(key => Number(key))
        .forEach((val: SearchType) => {
          this.updateUserStatus(userId, 2, val);
        });
    });
  }

  updateUserStatus(userId: string, status: number, type: SearchType): void {
    this.tabData[type].users.map(u => {
      if (userId === u.id) {
        u.status = status;
        this.cdr.detectChanges();
      }
    });
  }

  private fetchData(type: SearchType = this.searchType, isInitial: boolean = false): void {
    const state = this.tabData[type];
    if (!state.hasMoreData && !isInitial) return;

    this.searchSubject.next({ type, search: state.search });
  }

  onScroll(): void {
    const viewport = document.querySelector('.viewport') as HTMLElement;
    const scrollThreshold = 85;
    const { scrollTop, scrollHeight, clientHeight } = viewport;

    if (
      scrollHeight - scrollTop <= clientHeight + scrollThreshold &&
      !this.isLoading &&
      this.activeTabState.hasMoreData
    ) {
      this.activeTabState.currentPage++;
      this.searchSubject.next({ type: this.searchType, search: this.activeTabState.search });
    }
  }

  onSearchInput(input: string): void {
    this.search = input.trim();
    this.searchSubject.next({
      type: this.searchType,
      search: this.search,
    });
  }

  onMessageSent(receiverId: string): void {
    const state = this.activeTabState;
    const index = state.users.findIndex(user => user.id === receiverId);

    if (index !== -1) {
      const [receiver] = state.users.splice(index, 1);
      state.users = [receiver, ...state.users];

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

  private getPayload(state: { currentPage: number; search: string }) {
    return {
      userId: storage.getUserId(),
      pageNumber: state.currentPage,
      pageSize: 12,
      query: state.search,
      searchType: this.searchType,
      orderType: 0,
    };
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
