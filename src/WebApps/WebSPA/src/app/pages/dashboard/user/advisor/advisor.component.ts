import { CommonModule } from '@angular/common';
import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { UserRole } from '@lib/enums/user-role.enum';
import { Message, MessagePayload, NetworkChatPayload, NetworkItem, UserProfile } from '@lib/interfaces';
import { ErrorHandlerService, MessagingService, SignalrService, UserService } from '@lib/services';
import { common } from '@lib/utils';
import { storage } from '@lib/utils/storage/storage.utils';
import moment from 'moment';
import { BehaviorSubject, map, Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-advisor',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './advisor.component.html',
  styleUrls: ['./advisor.component.css'],
})
export class AdvisorComponent implements OnInit, OnDestroy, AfterViewInit {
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
  @ViewChild('contentContainer', { static: false }) contentContainer!: ElementRef;
  isContentOverflowing = false;
  private chatSubject = new BehaviorSubject<Message[]>([]);
  chat$ = this.chatSubject.asObservable().pipe(
    map(messages => {
      // Group messages by date
      const grouped = messages.reduce((acc: any, message) => {
        const date = moment(message.createdAt).startOf('day').format('YYYY-MM-DD');
        if (!acc[date]) {
          acc[date] = [];
        }
        acc[date].push(message);
        return acc;
      }, {});

      // Convert grouped object into an array with labels
      return Object.keys(grouped).map(date => {
        let label;
        const today = moment().startOf('day');
        const yesterday = moment().subtract(1, 'days').startOf('day');

        if (moment(date).isSame(today, 'day')) {
          label = 'Today';
        } else if (moment(date).isSame(yesterday, 'day')) {
          label = 'Yesterday';
        } else {
          label = moment(date).format('DD MMM YYYY');
        }

        return {
          date,
          label,
          messages: grouped[date],
        };
      });
    }),
  );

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
        this.scrollToBottom();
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
            this.scrollToBottom();
          }, 0);
        }
      },
      error: err => {
        this.isLoading = false;
        this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  onSendMessage(): void {
    if (this.isSending) {
      return;
    }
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
            this.scrollToBottom();
          }, 0);
        },
        error: err => {
          this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
        },
      });
    }
  }

  scrollToBottom(): void {
    if (this.contentContainer) {
      const contentElement = this.contentContainer?.nativeElement;
      contentElement.scrollTop = contentElement?.scrollHeight;
    }
  }

  ngAfterViewInit(): void {
    this.checkContentOverflow();
  }

  checkContentOverflow(): void {
    const contentElement = this.contentContainer?.nativeElement;
    this.isContentOverflowing = contentElement?.scrollHeight > contentElement?.clientHeight;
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
