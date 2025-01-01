import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { NetworkResponse, NetworkPayload, ConnectedUserNetworkResponse } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class NetworkService {
  constructor(private http: HttpClient) {}

  getNetwork(payload: NetworkPayload): Observable<ApiResponse<NetworkResponse>> {
    return this.http.get<ApiResponse<NetworkResponse>>(
      `${environment.API_BASE_URL}/agg/network/${payload.userId}?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}
      &orderType=${payload.orderType}&searchType=${payload.searchType}`,
    );
  }

  getConnectedUserNetwork(payload: NetworkPayload): Observable<ApiResponse<ConnectedUserNetworkResponse>> {
    return this.http.get<ApiResponse<ConnectedUserNetworkResponse>>(
      `${environment.API_BASE_URL}/agg/network/${payload.userId}/connectedusers?query=${payload.query}&pageNumber=${payload.pageNumber}&pageSize=${payload.pageSize}`,
    );
  }
}
