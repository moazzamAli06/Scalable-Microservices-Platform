import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { ClaimRequestResponse, claimStatus } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class JoinRequestService {
  constructor(private http: HttpClient) {}
    updateJoinRequestStatus(companyId: string, userId: string, status: claimStatus): Observable<ApiResponse<boolean>> {
        const body = { status }; // Create a JSON object for the request body

        return this.http.put<ApiResponse<boolean>>(`${environment.API_BASE_URL}/us/companyjoinRequest/${companyId}/${userId}/status`, body
      );
    }
}