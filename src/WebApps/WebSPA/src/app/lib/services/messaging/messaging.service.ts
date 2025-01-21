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

  private activeUser = new BehaviorSubject<ConnectedUser | NetworkItem | null>(null);

  getUsers(): ConnectedUser[] {
    return this.users;
  }

  setActiveUser(user: ConnectedUser | NetworkItem): void {
    console.log('user in service', user);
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
}
