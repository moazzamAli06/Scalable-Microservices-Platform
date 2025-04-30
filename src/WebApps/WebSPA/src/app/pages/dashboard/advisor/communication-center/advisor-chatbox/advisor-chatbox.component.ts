import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, EventEmitter, Output, ViewChild, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { ChatboxComponent } from '@lib/components/shared/chatbox/chatbox/chatbox.component';
import { NetworkChatPayload, Message, MessagePayload, NetworkItem } from '@lib/interfaces';
import { MessagingService, ErrorHandlerService, SignalrService } from '@lib/services';
import { storage } from '@lib/utils';
import {
  BehaviorSubject,
  catchError,
  distinctUntilChanged,
  EMPTY,
  map,
  Subject,
  switchMap,
  take,
  takeUntil,
  tap,
} from 'rxjs';

@Component({
  selector: 'app-advisor-chatbox',
  standalone: true,
  imports: [ButtonComponent, CommonModule, FormsModule, ChatboxComponent],
  templateUrl: './advisor-chatbox.component.html',
  styleUrl: './advisor-chatbox.component.css',
})
export class AdvisorChatboxComponent {
  @ViewChild(ChatboxComponent) chatboxComponent!: ChatboxComponent;
  isLoading = false;
  isCollapsed = false;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0;
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  currentUserId = storage.getUserId();
  activeUser: NetworkItem | null = null;
  newMessage = '';
  isSending = false;
  chatSubject = new BehaviorSubject<Message[]>([]);
  private userMessagesTrigger$ = new Subject<{ payload: NetworkChatPayload; isPreviousMessages: boolean }>();

  @Output() messageSent = new EventEmitter<string>(); // Define Output event
  destroy$ = new Subject<void>();

  private hasWelcomeMessageBeenSent = new Map<string, boolean>(); // Store sent messages by user ID

  constructor(
    private messagingService: MessagingService,
    private _errorHandler: ErrorHandlerService,
    private _signalrService: SignalrService,
    private cdr: ChangeDetectorRef, // Inject ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    // Listen to events from the Network Hub
    this.receiveMessage();
    this.getActiveUser();
    this.userMessagesTrigger$
      .pipe(
        takeUntil(this.destroy$),
        tap(() => (this.isLoading = true)),
        switchMap(({ payload, isPreviousMessages }) =>
          this.messagingService.getUserMessages(payload).pipe(
            catchError(err => {
              this.isLoading = false;
              this._errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
              return EMPTY; // Stop further flow on error
            }),
            map(response => ({ response, isPreviousMessages })),
          ),
        ),
      )
      .subscribe(({ response, isPreviousMessages }) => {
        if (response.data) {
          const updatedChat = [...response.data, ...this.chatSubject.getValue()];
          const sortedChat = updatedChat.sort(
            (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
          );
          this.chatSubject.next(sortedChat);

          this.totalItems = response.totalRecords;
          this.currentPage = response.pageNumber;
          this.totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
        }

        this.isLoading = false;

        if (!isPreviousMessages) {
          setTimeout(() => this.chatboxComponent.scrollToBottom(), 0);
        }
      });
  }

  receiveMessage(): void {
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

  getActiveUser(): void {
    this.messagingService
      .getActiveUser()
      .pipe(takeUntil(this.destroy$), distinctUntilChanged())
      .subscribe(user => {
        this.chatSubject.next([]);
        this.currentPage = 1;
        this.newMessage = '';
        this.activeUser = user as NetworkItem;
        this.cdr.detectChanges();

        if (user) {
          const payload: NetworkChatPayload = {
            userId: storage.getUserId(),
            connectedUserId: user.id,
            pageNumber: this.currentPage,
            pageSize: this.itemsPerPage,
          };

          // Check if welcome message was already sent
          if (!this.hasWelcomeMessageBeenSent.get(user.id)) {
            this.sendWelcomeMessage(user.id);
          }
          this.getUserMessages(payload);
        }
      });
  }

  sendWelcomeMessage(userId: string): void {
    this.messagingService
      .getSendWelcomeMessage()
      .pipe(take(1), takeUntil(this.destroy$))
      .subscribe(sendWelcomeMessage => {
        if (sendWelcomeMessage) {
          this.newMessage = "Hi there! I'm here to help you with your business. Let's chat!";
          this.onSendWelcomeMessage();
          this.messagingService.setSendWelcomeMessage(false);
          this.hasWelcomeMessageBeenSent.set(userId, true); // Mark welcome message as sent
        }
      });
  }

  getUserMessages(payload: NetworkChatPayload, isPreviousMessages: boolean = false): void {
    this.userMessagesTrigger$.next({ payload, isPreviousMessages });
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && !this.isLoading && this.currentPage < this.totalPages) {
      this.currentPage += 1;
      this.loadPreviousMessages();
    }
  }

  loadPreviousMessages(): void {
    if (this.currentPage > 1 && this.activeUser?.id) {
      this.isLoading = true;
      const payload: NetworkChatPayload = {
        userId: this.currentUserId,
        connectedUserId: this.activeUser?.id || '',
        pageNumber: this.currentPage,
        pageSize: this.itemsPerPage,
      };

      this.getUserMessages(payload, true);
    }
  }

  onSendWelcomeMessage(): void {
    if (this.isSending) {
      return;
    }
    if (this.activeUser && this.newMessage.trim()) {
      const payload: MessagePayload = {
        senderId: this.currentUserId,
        receiverId: this.activeUser.id,
        messageText: this.newMessage.trim(),
        createdAt: new Date(),
        isRead: false,
      };
      this.isSending = true;

      this.messagingService
        .sendMessage(payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.newMessage = '';
            this.isSending = false;
            const currentChat = this.chatSubject.getValue();
            this.messageSent.emit(payload.receiverId);
            this.messagingService.welcomeMessageSent(payload.receiverId);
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

      this.messagingService
        .sendMessage(payload)
        .pipe(takeUntil(this.destroy$))
        .subscribe({
          next: () => {
            this.newMessage = '';
            this.isSending = false;
            const currentChat = this.chatSubject.getValue();
            this.messageSent.emit(payload.receiverId);
            this.messagingService.welcomeMessageSent(payload.receiverId);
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
    // Scroll to the bottom of the chatbox
    setTimeout(() => {
      this.chatboxComponent.scrollToBottom();
    }, 0);
  }

  closeChat(): void {
    this.messagingService.setChatWindowState();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
