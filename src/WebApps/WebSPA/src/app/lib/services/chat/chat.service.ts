import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, Subject } from 'rxjs';
import { map, takeUntil } from 'rxjs/operators';
import { MessagingService, ErrorHandlerService, SignalrService } from '@lib/services';
import { Message, NetworkChatPayload, MessagePayload } from '@lib/interfaces';
import { storage } from '@lib/utils';

@Injectable({
  providedIn: 'root',
})
export class ChatService {
  private isLoading = new Map<string, BehaviorSubject<boolean>>();
  private isSending = new Map<string, BehaviorSubject<boolean>>();
  private pagination = new Map<
    string,
    { currentPage: number; itemsPerPage: number; totalItems: number; totalPages: number }
  >();
  private currentUserId = storage.getUserId();
  private destroy$ = new Subject<void>();
  // Service
  private chatSubjects = new Map<string, BehaviorSubject<Message[]>>();
  private scrollToBottomSubjects = new Map<string, Subject<void>>();
  private newMessageClearedSubjects = new Map<string, Subject<void>>();
  private newMessageReceivedSubject = new Subject<string>();
  public newMessageReceived$ = this.newMessageReceivedSubject.asObservable();

  constructor(
    private messagingService: MessagingService,
    private errorHandler: ErrorHandlerService,
    private signalrService: SignalrService,
  ) {
    this.setupSignalR();
  }

  setupSignalR(): void {
    this.signalrService.onNetworkEvent('ReceiveMessage', message => {
      const otherUserId = message.SenderId === this.currentUserId ? message.ReceiverId : message.SenderId;
      if (!this.chatSubjects.has(otherUserId)) {
        this.chatSubjects.set(otherUserId, new BehaviorSubject<Message[]>([]));
      }
      const chatSubject = this.chatSubjects.get(otherUserId)!;
      const currentChat = chatSubject.getValue();

      const isDuplicate = currentChat.some(
        m => m.id === message.Id || (m.messageText === message.MessageText && m.createdAt === message.CreatedAt),
      );

      if (!isDuplicate) {
        chatSubject.next([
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
        this.newMessageReceivedSubject.next(otherUserId);
        const scrollSubject = this.scrollToBottomSubjects.get(otherUserId);
        if (scrollSubject) {
          scrollSubject.next();
        }
      }
    });
  }

  /* getChat$(connectedUserId: string): Observable<Message[]> {
    this.ensureChatState(connectedUserId);
    return this.chatSubjects.get(connectedUserId)!.asObservable();
  } */

  getChat$(connectedUserId: string): Observable<Message[]> {
    if (!this.chatSubjects.has(connectedUserId)) {
      this.chatSubjects.set(connectedUserId, new BehaviorSubject<Message[]>([]));
    }
    return this.chatSubjects.get(connectedUserId)!.asObservable();
  }

  getScrollToBottom$(connectedUserId: string): Observable<void> {
    if (!this.scrollToBottomSubjects.has(connectedUserId)) {
      this.scrollToBottomSubjects.set(connectedUserId, new Subject<void>());
    }
    return this.scrollToBottomSubjects.get(connectedUserId)!;
  }

  getIsLoading$(connectedUserId: string): Observable<boolean> {
    this.ensureChatState(connectedUserId);
    return this.isLoading.get(connectedUserId)!.asObservable();
  }

  getIsSending$(connectedUserId: string): Observable<boolean> {
    this.ensureChatState(connectedUserId);
    return this.isSending.get(connectedUserId)!.asObservable();
  }

  /* getScrollToBottom$(connectedUserId: string): Observable<void> {
    this.ensureChatState(connectedUserId);
    return this.scrollToBottomSubjects.get(connectedUserId)!.asObservable();
  } */

  getNewMessageCleared$(connectedUserId: string): Observable<void> {
    this.ensureChatState(connectedUserId);
    return this.newMessageClearedSubjects.get(connectedUserId)!.asObservable();
  }

  private ensureChatState(connectedUserId: string): void {
    if (!this.chatSubjects.has(connectedUserId)) {
      this.chatSubjects.set(connectedUserId, new BehaviorSubject<Message[]>([]));
      this.isLoading.set(connectedUserId, new BehaviorSubject<boolean>(false));
      this.isSending.set(connectedUserId, new BehaviorSubject<boolean>(false));
      this.scrollToBottomSubjects.set(connectedUserId, new Subject<void>());
      this.newMessageClearedSubjects.set(connectedUserId, new Subject<void>());
      this.pagination.set(connectedUserId, {
        currentPage: 1,
        itemsPerPage: 12,
        totalItems: 0,
        totalPages: 0,
      });
    }
  }

  initializeChat(connectedUserId: string): void {
    this.ensureChatState(connectedUserId);
    const chatSubject = this.chatSubjects.get(connectedUserId)!;
    chatSubject.next([]);
    const pagination = this.pagination.get(connectedUserId)!;
    pagination.currentPage = 1;
    pagination.totalItems = 0;
    pagination.totalPages = 0;
    this.fetchMessages(connectedUserId);
  }

  fetchMessages(connectedUserId: string, isPreviousMessages: boolean = false): void {
    this.ensureChatState(connectedUserId);
    const pagination = this.pagination.get(connectedUserId)!;
    const payload: NetworkChatPayload = {
      userId: this.currentUserId,
      connectedUserId,
      pageNumber: pagination.currentPage,
      pageSize: pagination.itemsPerPage,
    };

    const isLoading = this.isLoading.get(connectedUserId)!;
    isLoading.next(true);
    this.messagingService.getUserMessages(payload).subscribe({
      next: response => {
        if (response.data) {
          const chatSubject = this.chatSubjects.get(connectedUserId)!;
          const currentChat = chatSubject.getValue();
          const updatedChat = isPreviousMessages
            ? [...response.data, ...currentChat]
            : [...currentChat, ...response.data];
          const sortedChat = updatedChat.sort(
            (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
          );
          chatSubject.next(sortedChat);
          isLoading.next(false);
          pagination.totalItems = response.totalRecords;
          pagination.currentPage = response.pageNumber;
          pagination.totalPages = Math.ceil(pagination.totalItems / pagination.itemsPerPage);
          if (!isPreviousMessages) {
            const scrollSubject = this.scrollToBottomSubjects.get(connectedUserId)!;
            scrollSubject.next();
          }
        }
      },
      error: err => {
        isLoading.next(false);
        this.errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  sendMessage(connectedUserId: string, messageText: string): void {
    this.ensureChatState(connectedUserId);
    const isSending = this.isSending.get(connectedUserId)!;
    if (isSending.getValue() || !messageText.trim()) {
      return;
    }

    const payload: MessagePayload = {
      senderId: this.currentUserId,
      receiverId: connectedUserId,
      messageText: messageText.trim(),
      createdAt: new Date(),
      isRead: false,
    };

    isSending.next(true);
    this.messagingService.sendMessage(payload).subscribe({
      next: () => {
        const chatSubject = this.chatSubjects.get(connectedUserId)!;
        const currentChat = chatSubject.getValue();
        chatSubject.next([
          ...currentChat,
          {
            id: '',
            senderId: this.currentUserId,
            receiverId: connectedUserId,
            messageText: payload.messageText,
            createdAt: payload.createdAt,
            isRead: true,
          },
        ]);
        isSending.next(false);
        const newMessageClearedSubject = this.newMessageClearedSubjects.get(connectedUserId)!;
        newMessageClearedSubject.next();
        const scrollSubject = this.scrollToBottomSubjects.get(connectedUserId)!;
        scrollSubject.next();
      },
      error: err => {
        isSending.next(false);
        this.errorHandler.showMessage({ severity: 'error', summary: '', detail: err.message });
      },
    });
  }

  loadPreviousMessages(connectedUserId: string): void {
    this.ensureChatState(connectedUserId);
    const pagination = this.pagination.get(connectedUserId)!;
    if (pagination.currentPage < pagination.totalPages) {
      pagination.currentPage += 1;
      this.fetchMessages(connectedUserId, true);
    }
  }

  reset(connectedUserId: string): void {
    this.ensureChatState(connectedUserId);
    const chatSubject = this.chatSubjects.get(connectedUserId)!;
    chatSubject.next([]);
    const pagination = this.pagination.get(connectedUserId)!;
    pagination.currentPage = 1;
    pagination.totalItems = 0;
    pagination.totalPages = 0;
    const isLoading = this.isLoading.get(connectedUserId)!;
    isLoading.next(false);
    const isSending = this.isSending.get(connectedUserId)!;
    isSending.next(false);
    const newMessageClearedSubject = this.newMessageClearedSubjects.get(connectedUserId)!;
    newMessageClearedSubject.next();
  }

  clearChatState(connectedUserId: string): void {
    this.chatSubjects.delete(connectedUserId);
    this.isLoading.delete(connectedUserId);
    this.isSending.delete(connectedUserId);
    this.pagination.delete(connectedUserId);
    this.scrollToBottomSubjects.delete(connectedUserId);
    this.newMessageClearedSubjects.delete(connectedUserId);
  }

  destroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    this.chatSubjects.clear();
    this.isLoading.clear();
    this.isSending.clear();
    this.pagination.clear();
    this.scrollToBottomSubjects.clear();
    this.newMessageClearedSubjects.clear();
  }
}
