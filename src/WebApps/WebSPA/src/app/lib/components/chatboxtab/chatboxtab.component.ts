import { AfterViewInit, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MessagingService, ErrorHandlerService } from '@lib/services';
import { ConnectedUser,NetworkChatPayload, Message } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { storage } from '@lib/utils';

@Component({
  selector: 'app-chatboxtab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './chatboxtab.component.html',
  styleUrl: './chatboxtab.component.css'
})
export class ChatboxtabComponent implements OnInit, AfterViewInit{
  isLoading = false;
  isCollapsed = true;
  currentPage = 1;
  itemsPerPage = 12;
  totalItems = 0; // For example, set the total items count from an API
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);
  currentUserId = storage.getUserId();
  activeUser: ConnectedUser | null = null;
  newMessage: string = '';
  chat: Message[] = [];
  @ViewChild('contentContainer', { static: false }) contentContainer!: ElementRef;
  isContentOverflowing = false;

  constructor(private messagingService: MessagingService,
    private _errorHandler: ErrorHandlerService
  ) {}

  ngOnInit() {
    this.messagingService.getActiveUser().subscribe((user) => {
      this.activeUser = user;
      if(user){
        const payload: NetworkChatPayload = {
              userId: storage.getUserId(),
              connectedUserId: user.id,
              pageNumber: this.currentPage,
              pageSize: this.itemsPerPage
            };

        this.messagingService.getUserMessages(payload).subscribe({
          next: response => {
            if (response.data) {
              response.data.forEach(chatItem => {
                // Process each chat item here if needed
                this.chat.unshift(chatItem);
              });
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
    });
  }

  ngAfterViewInit(): void {
    this.checkContentOverflow();
  }

  checkContentOverflow(): void {
    const contentElement = this.contentContainer.nativeElement;
    this.isContentOverflowing = contentElement.scrollHeight > contentElement.clientHeight;
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && !this.isLoading) {
      //this.loadPreviousMessages();
    }
  }

  onSendMessage() {
    if (this.activeUser && this.newMessage.trim()) {
      this.chat.unshift({
        id:'',
        senderId : this.currentUserId,
        receiverId: this.activeChatUser.id,
        messageText: this.newMessage.trim(),
        createdAt: new Date(),
        isRead: true
      });
    }
  }

  activeChatUser: any = {
    name: 'Albert White',
  };

  toggleCollapse() {
    this.isCollapsed = !this.isCollapsed;
  }

  closeChat() {
    // console.log('Chat closed');
    this.messagingService.setChatWindowState();
  }
}
