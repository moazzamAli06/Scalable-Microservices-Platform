import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output, ViewChild } from '@angular/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { ChatboxComponent } from '@lib/components/shared/chatbox/chatbox.component';
import { ConnectedUser, Message, NetworkItem } from '@lib/interfaces';
import { ChatService, MessagingService, SignalrService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, Subject, take, takeUntil } from 'rxjs';

@Component({
  selector: 'app-advisor-chatbox',
  standalone: true,
  imports: [ButtonComponent, CommonModule, ChatboxComponent, TranslateModule],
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
  activeUser: ConnectedUser | NetworkItem | null = null;
  newMessage = '';
  chatSubject = new BehaviorSubject<Message[]>([]);

  @Output() messageSent = new EventEmitter<string>(); // Define Output event
  destroy$ = new Subject<void>();

  private hasWelcomeMessageBeenSent = new Map<string, boolean>(); // Store sent messages by user ID

  constructor(
    private messagingService: MessagingService,
    private chatService: ChatService,
    private _signalrService: SignalrService,
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    // Listen to events from the Network Hub
    this.getActiveUser();
    this.receiveMessage();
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
      .pipe(takeUntil(this.destroy$))
      .subscribe(user => {
        this.activeUser = user;
        if (user) {
          this.chatService.initializeChat(user.id);
          // Check if welcome message was already sent
          if (!this.hasWelcomeMessageBeenSent.get(user.id)) {
            this.sendWelcomeMessage(user.id);
          }
        } else {
          this.chatService.reset(this.activeUser?.id || '');
        }
      });
  }

  sendWelcomeMessage(userId: string): void {
    this.messagingService
      .getSendWelcomeMessage()
      .pipe(take(1), takeUntil(this.destroy$))
      .subscribe(sendWelcomeMessage => {
        if (sendWelcomeMessage) {
          this.newMessage = this.translate.instant("advisorChatbox.welcomeMessage");
          this.onSendWelcomeMessage();
          this.messagingService.setSendWelcomeMessage(false);
          this.hasWelcomeMessageBeenSent.set(userId, true); // Mark welcome message as sent
        }
      });
  }

  onSendWelcomeMessage(): void {
    if (this.activeUser && this.newMessage.trim()) {
      this.chatService.sendMessage(this.activeUser.id, this.newMessage.trim());
      this.messageSent.emit(this.activeUser.id);
      this.messagingService.welcomeMessageSent(this.activeUser.id);
    }
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && this.activeUser) {
      this.chatService.loadPreviousMessages(this.activeUser.id);
    }
  }

  onSendMessage(message: string): void {
    if (this.activeUser) {
      this.chatService.sendMessage(this.activeUser.id, message);
      this.messageSent.emit(this.activeUser.id);
    }
  }

  toggleCollapse(): void {
    this.isCollapsed = !this.isCollapsed;
    // this.newMessageRecieved = false;
    setTimeout(() => this.chatboxComponent.scrollToBottom(), 0);
  }

  closeChat(): void {
    if (this.activeUser) {
      this.chatService.clearChatState(this.activeUser.id);
    }
    this.messagingService.setChatWindowState();
    this.activeUser = null;
    this.isCollapsed = true;
  }

  ngOnDestroy(): void {
    if (this.activeUser) {
      this.chatService.clearChatState(this.activeUser.id);
    }
    this.destroy$.next();
    this.destroy$.complete();
    this.chatService.destroy();
  }
}
