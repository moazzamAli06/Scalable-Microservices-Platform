import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { NotificationResponse, NotificationPayload } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  constructor(private http: HttpClient) {}

  getNotifications(payload: NotificationPayload): Observable<ApiResponse<NotificationResponse>> {
    return this.http.get<ApiResponse<NotificationResponse>>(
      `${environment.API_BASE_URL}/agg/notification/${payload.userId}?pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}`,
    );
  }

  removeNotification(notificationId: string): Observable<ApiResponse<boolean>> {
      return this.http.delete<ApiResponse<boolean>>(`${environment.API_BASE_URL}/notif/notification/${notificationId}`);
    }
}
