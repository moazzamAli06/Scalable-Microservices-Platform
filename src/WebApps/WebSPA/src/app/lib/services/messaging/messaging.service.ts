import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';
import { environment } from '@env/environment';
import { ConnectedUser, NetworkChatPayload, MessageResponse, MessagePayload, NetworkItem } from '@lib/interfaces';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MessagingService {
  constructor(private http: HttpClient) {}
  private users: ConnectedUser[] = [];

  private welcomeMessageUserSubject = new BehaviorSubject<string | null>(null);
  private communicationCenterTabsHandlingSubject = new BehaviorSubject<boolean>(false);
  isMessageSent$ = this.welcomeMessageUserSubject.asObservable();
  switchAdvisorTab$ = this.communicationCenterTabsHandlingSubject.asObservable();

  private activeUser = new BehaviorSubject<ConnectedUser | NetworkItem | null>(null);
  private sendWelcomeMessage = new BehaviorSubject<boolean>(false);

  getUsers(): ConnectedUser[] {
    return this.users;
  }

  setActiveUser(user: ConnectedUser | NetworkItem | null): void {
    this.activeUser.next(user);
  }

  setChatWindowState(): void {
    this.activeUser.next(null);
  }

  getActiveUser(): Observable<ConnectedUser | null | NetworkItem> {
    return this.activeUser.asObservable();
  }

  getUserMessages(payload: NetworkChatPayload): Observable<MessageResponse> {
    return this.http.get<MessageResponse>(
      `${environment.API_BASE_URL}/net/message?userId=${payload.userId}&connectedUserId=${payload.connectedUserId}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}`,
    );
  }

  sendMessage(payload: MessagePayload): Observable<boolean> {
    return this.http.post<boolean>(`${environment.API_BASE_URL}/net/message`, payload);
  }

  setSendWelcomeMessage(payload: boolean): void {
    this.sendWelcomeMessage.next(payload);
  }

  welcomeMessageSent(userId: string) {
    this.welcomeMessageUserSubject.next(userId);
  }

  getSendWelcomeMessage(): Observable<boolean> {
    return this.sendWelcomeMessage.asObservable();
  }

  triggerAdvisorChatTab() {
    this.communicationCenterTabsHandlingSubject.next(true);
  }

  isTabChanged(): Observable<boolean> {
    return this.communicationCenterTabsHandlingSubject.asObservable();
  }
}
