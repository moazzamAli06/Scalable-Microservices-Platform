import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ChatboxComponent } from '@lib/components/shared/chatbox/chatbox/chatbox.component';
import { UserRole } from '@lib/enums/user-role.enum';
import { Message, MessagePayload, NetworkChatPayload, NetworkItem } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, SignalrService, UserService } from '@lib/services';
import { common } from '@lib/utils';
import { storage } from '@lib/utils/storage/storage.utils';
import { BehaviorSubject, Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-advisor',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule, ChatboxComponent],
  templateUrl: './advisor.component.html',
  styleUrls: ['./advisor.component.css'],
})
export class AdvisorComponent implements OnInit, OnDestroy {
  @ViewChild(ChatboxComponent) chatboxComponent!: ChatboxComponent;
  private destroy$ = new Subject<void>();
  advisorDetails: NetworkItem | null = null;
  isLoading = false;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  commonUtils = common;
  userRoles = UserRole;
  userRole = storage.getUserRole();
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  currentUserId = storage.getUserId();
  newMessage = '';
  isSending = false;
  advisorId = '';
  chatSubject = new BehaviorSubject<Message[]>([]);

  constructor(
    private userService: UserService,
    private messagingService: MessagingService,
    private _errorHandler: ErrorHandlerService,
    private _signalrService: SignalrService,
  ) {}

  ngOnInit() {
    this.receiveMessages();
    this.userService.user$
      .pipe(
        takeUntil(this.destroy$), // Cleanup when the component is destroyed
      )
      .subscribe(user => {
        if (user?.advisorId) {
          this.advisorId = user.advisorId;
          this.userService
            .getOtherUserProfile(user.advisorId)
            .pipe(takeUntil(this.destroy$))
            .subscribe(advisor => {
              if (advisor.success) {
                this.advisorDetails = advisor.data as unknown as NetworkItem;
              }
            });
          this.getMessages(user.advisorId);
        }
      });
  }

  receiveMessages(): void {
    this._signalrService.onNetworkEvent('ReceiveMessage', message => {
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
      setTimeout(() => {
        this.chatboxComponent.scrollToBottom();
      }, 0);
    });
  }

  getMessages(advisorId: string): void {
    const payload: NetworkChatPayload = {
      userId: this.currentUserId,
      connectedUserId: advisorId,
      pageNumber: this.currentPage,
      pageSize: this.itemsPerPage,
    };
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

  onSendMessage(message: string): void {
    if (this.isSending) {
      return;
    }
    this.newMessage = message;
    if (this.advisorDetails && this.newMessage.trim()) {
      const payload: MessagePayload = {
        senderId: this.currentUserId,
        receiverId: this.advisorDetails.id,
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
              receiverId: this.advisorDetails?.id || '',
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
        connectedUserId: this.advisorDetails?.id || '',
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

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
