import { Component, OnInit, inject } from '@angular/core';
import { ChatboxtabComponent } from '@lib/components';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { ErrorHandlerService, UserService } from '@lib/services';
import { Subject, takeUntil } from 'rxjs';
import { storage } from '@lib/utils';
import { NetworkPayload, UserProfile } from '@lib/interfaces';
import { ConnectedUser } from '@lib/interfaces';
import { NetworkService } from '@lib/services/network/network.service';
@Component({
  selector: 'app-networktab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './networktab.component.html',
  styleUrl: './networktab.component.css',
})
export class NetworktabComponent implements OnInit {
  isCollapsed = true;
  search = '';
  isLoading = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0; // For example, set the total items count from an API
  userService = inject(UserService);
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  private destroy$ = new Subject<void>();
  users: ConnectedUser[] = [];
  _userInfo: UserProfile | null = storage.getUserInfo();

  constructor(
    private _messagingService: MessagingService,
    private _networkService: NetworkService,
    private _errorHandler: ErrorHandlerService,
  ) {}

  ngOnInit() {

    // Subscribe to user data
    this.userService.user$.subscribe(user => {
      this._userInfo = user;
    });

    const payload: NetworkPayload = {
      userId: storage.getUserId(),
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
      query: this.search,
      searchType: null,
      orderType: null,
    };
    this._networkService
      .getConnectedUserNetwork(payload)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: response => {
          if (response.success) {
            this.users = response.data.data;
            this.totalItems = response.data.totalRecords;
            this.currentPage = response.data.pageNumber;
            this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
            this.isLoading = false;
          }
        },
        error: err => {
          this.isLoading = false;
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
  }
  
  openChat(user: ConnectedUser) {
    this._messagingService.setActiveUser(user);
  }

  toggleCollapse() {
    this.isCollapsed = !this.isCollapsed;
  }

  closeMessaging() {
    console.log('Messaging closed');
  }
}
