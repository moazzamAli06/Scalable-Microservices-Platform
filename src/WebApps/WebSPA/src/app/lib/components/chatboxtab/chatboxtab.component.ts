import { AfterViewInit, ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MessagingService, ErrorHandlerService } from '@lib/services';
import { ConnectedUser, NetworkChatPayload, Message, MessagePayload, NetworkItem } from '@lib/interfaces';
import { SignalrService } from '@lib/services';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { storage, common } from '@lib/utils';
import { BehaviorSubject, filter } from 'rxjs';
import { UserRole } from '@lib/enums/user-role.enum';
import { NavigationStart, Router } from '@angular/router';
import { NavigationService } from '@lib/services/navigation/navigation.service';
import { ChatboxComponent } from '../shared/chatbox/chatbox/chatbox.component';

@Component({
  selector: 'app-chatboxtab',
  standalone: true,
  imports: [CommonModule, FormsModule, ChatboxComponent],
  templateUrl: './chatboxtab.component.html',
  styleUrl: './chatboxtab.component.css',
})
export class ChatboxtabComponent implements OnInit {
  isLoading = false;
  isCollapsed = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  userRoles = UserRole;
  userRole = storage.getUserRole();
  commonUtils = common;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  currentUserId = storage.getUserId();
  newMessageRecieved = false;
  activeUser: ConnectedUser | NetworkItem | null = null;
  newMessage = '';
  isSending = false;
  cameFromDashboard = false;
  chatSubject = new BehaviorSubject<Message[]>([]);
  @ViewChild(ChatboxComponent) chatboxComponent!: ChatboxComponent;

  constructor(
    private messagingService: MessagingService,
    private _errorHandler: ErrorHandlerService,
    private _signalrService: SignalrService,
    private navigationService: NavigationService,
    private router: Router,
    private cdr: ChangeDetectorRef, // Inject ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.checkUserStatus();
    const prevRoute = this.navigationService.previousUrl;
    if ((prevRoute && prevRoute.includes('/')) || prevRoute === null) {
      this.cameFromDashboard = true;
    }
    this.router.events.pipe(filter(event => event instanceof NavigationStart)).subscribe(() => {
      this.isCollapsed = true; // Collapse chatbox on any navigation
      this.cdr.detectChanges(); // Ensure UI updates
    });
    // Listen to events from the Network Hub
    this._signalrService.onNetworkEvent('ReceiveMessage', message => {
      this.newMessageRecieved = true;
      const currentChat = this.chatSubject.getValue();
      this.chatSubject.next([
        ...currentChat,
        {
          id: message.Id,
          senderId: message.SenderId,
          receiverId: message.ReceiverId,
          messageText: message.MessageText,
          createdAt: message.CreatedAt,
          isRead: message.IsRead,
        },
      ]);
      this.cdr.detectChanges();
      // Scroll to the bottom of the chatbox
      setTimeout(() => {
        this.chatboxComponent.scrollToBottom();
      }, 0);
    });

    this.messagingService.getActiveUser().subscribe(user => {
      this.chatSubject.next([]);
      this.currentPage = 1;
      this.activeUser = user;
      this.newMessage = '';
      this.cdr.detectChanges();

      if (user) {
        const payload: NetworkChatPayload = {
          userId: storage.getUserId(),
          connectedUserId: user.id,
          pageNumber: this.currentPage,
          pageSize: this.itemsPerPage,
        };
        if (this.cameFromDashboard && this.userRole === this.userRoles.Advisor) {
          this.isCollapsed = true;
          this.cameFromDashboard = false;
        } else {
          this.isCollapsed = false;
        }
        this.messagingService.getUserMessages(payload).subscribe({
          next: response => {
            if (response.data) {
              this.chatSubject.next([]);
              const updatedChat = [...response.data, ...this.chatSubject.getValue()];
              const sortedChat = updatedChat.sort(
                (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
              );
              this.chatSubject.next(sortedChat);
              this.totalItems = response.totalRecords;
              this.currentPage = response.pageNumber;
              this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
              this.isLoading = false;
              // Scroll to the bottom of the chatbox
              setTimeout(() => {
                this.chatboxComponent.scrollToBottom();
              }, 0);
            }
          },
          error: err => {
            this.isLoading = false;
            this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
          },
        });
      }
    });
  }

  checkUserStatus(): void {
    this._signalrService.onNetworkEvent('UserIsOnline', (userId: string) => {
      if (userId === this.activeUser?.id) {
        this.activeUser.status = 0;
        this.cdr.detectChanges();
      }
    });

    this._signalrService.onNetworkEvent('UserIsOffline', (userId: string) => {
      if (userId === this.activeUser?.id) {
        this.activeUser.status = 2;
        this.cdr.detectChanges();
      }
    });
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && !this.isLoading && this.currentPage < this.totalPages) {
      this.currentPage += 1;
      this.loadPreviousMessages();
    }
  }

  loadPreviousMessages(): void {
    if (this.currentPage > 1) {
      this.isLoading = true;
      const payload: NetworkChatPayload = {
        userId: this.currentUserId,
        connectedUserId: this.activeUser?.id || '',
        pageNumber: this.currentPage,
        pageSize: this.itemsPerPage,
      };

      this.messagingService.getUserMessages(payload).subscribe({
        next: response => {
          if (response.data) {
            const updatedChat = [...response.data, ...this.chatSubject.getValue()];
            const sortedChat = updatedChat.sort(
              (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
            );
            this.chatSubject.next(sortedChat);
            this.totalItems = response.totalRecords;
            this.currentPage = response.pageNumber;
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
  }

  onSendMessage(message: string): void {
    if (this.isSending) {
      return;
    }
    this.newMessage = message;
    if (this.activeUser && this.newMessage.trim()) {
      const payload: MessagePayload = {
        senderId: this.currentUserId,
        receiverId: this.activeUser.id,
        messageText: this.newMessage.trim(),
        createdAt: new Date(),
        isRead: false,
      };

      this.isSending = true;

      this.messagingService.sendMessage(payload).subscribe({
        next: () => {
          this.newMessage = '';
          this.isSending = false;
          const currentChat = this.chatSubject.getValue();
          this.chatSubject.next([
            ...currentChat,
            {
              id: '',
              senderId: this.currentUserId,
              receiverId: this.activeUser?.id || '',
              messageText: payload.messageText,
              createdAt: payload.createdAt,
              isRead: true,
            },
          ]);
          // Scroll to the bottom of the chatbox
          setTimeout(() => {
            this.chatboxComponent.scrollToBottom();
          }, 0);
        },
        error: err => {
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
    }
  }

  toggleCollapse(): void {
    this.isCollapsed = !this.isCollapsed;
    this.newMessageRecieved = false;
    // Scroll to the bottom of the chatbox
    setTimeout(() => {
      this.chatboxComponent.scrollToBottom();
    }, 0);
  }

  closeChat(): void {
    this.messagingService.setChatWindowState();
  }
}
