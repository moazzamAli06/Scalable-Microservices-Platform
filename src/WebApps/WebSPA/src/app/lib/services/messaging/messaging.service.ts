import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';
import { environment } from '@env/environment';
import { ConnectedUser, NetworkChatPayload, MessageResponse, MessagePayload } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class MessagingService {
  constructor(private http: HttpClient) {}
  private users: ConnectedUser[] = [];

  private activeUser = new BehaviorSubject<ConnectedUser | null>(null);

  getUsers() {
    return this.users;
  }

  setActiveUser(user: ConnectedUser) {
    console.log('user in service', user);

    this.activeUser.next(user);
  }

  setChatWindowState() {
    this.activeUser.next(null);
  }

  getActiveUser() {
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
