import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { NetworkResponse, NetworkPayload, ConnectedUserNetworkResponse, InvitePayload, Invite } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class NetworkService {
  constructor(private http: HttpClient) {}

  getNetwork(payload: NetworkPayload): Observable<ApiResponse<NetworkResponse>> {
    return this.http.get<ApiResponse<NetworkResponse>>(
      `${environment.API_BASE_URL}/agg/network?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}&orderType=${payload.orderType}&searchType=${payload.searchType}`,
    );
  }

  getConnectedUserNetwork(payload: NetworkPayload): Observable<ApiResponse<ConnectedUserNetworkResponse>> {
    return this.http.get<ApiResponse<ConnectedUserNetworkResponse>>(
      `${environment.API_BASE_URL}/agg/network/connectedUsers?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}`,
    );
  }

  getUnconnectedUserNetwork(payload: NetworkPayload): Observable<ApiResponse<NetworkResponse>> {
    return this.http.get<ApiResponse<NetworkResponse>>(
      `${environment.API_BASE_URL}/agg/network/unconnectedUsers?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}`,
    );
  }

  getAdvisorEntrepreneurs(payload: NetworkPayload): Observable<ApiResponse<ConnectedUserNetworkResponse>> {
    return this.http.get<ApiResponse<ConnectedUserNetworkResponse>>(
      `${environment.API_BASE_URL}/agg/advisor/entrepreneurs?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}&orderType=${payload.orderType}`,
    );
  }

  getAdvisorUncontectedEntrepreneurs(): Observable<ApiResponse<ConnectedUserNetworkResponse>> {
    return this.http.get<ApiResponse<ConnectedUserNetworkResponse>>(
      `${environment.API_BASE_URL}/agg/advisor/uncontacted-entrepreneurs`,
    );
  }

  getAdvisorAssignedUsers(payload: NetworkPayload): Observable<ApiResponse<NetworkResponse>> {
    return this.http.get<ApiResponse<NetworkResponse>>(
      `${environment.API_BASE_URL}/agg/advisor/assigned-users?subscriptionType=${payload.searchType}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}&query=${payload.query}`,
    );
  }

  sendInvite(payload: InvitePayload): Observable<ApiResponse<Invite>> {
    return this.http.post<ApiResponse<Invite>>(`${environment.API_BASE_URL}/net/invitationRequest`, payload);
  }

  acceptInvite(payload: InvitePayload): Observable<ApiResponse<boolean>> {
    return this.http.put<ApiResponse<boolean>>(
      `${environment.API_BASE_URL}/agg/invitationRequest`,
      payload,
    );
  }
  rejectInvite(payload: InvitePayload): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(
      `${environment.API_BASE_URL}/net/invitationRequest/${payload.senderId}`,
    );
  }
}
