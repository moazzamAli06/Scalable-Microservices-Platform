import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { ClaimRequestResponse, claimStatus } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ClaimService {
  constructor(private http: HttpClient) {}

    
    getClaimRequests(pageNumber:number, pageSize: number): Observable<ApiResponse<ClaimRequestResponse>> {
      return this.http.get<ApiResponse<ClaimRequestResponse>>(
        `${environment.API_BASE_URL}/agg/company/claims?pageNumber=${pageNumber}&pageSize=${pageSize}`
      );
    }
    updateClaimStatus(companyId: string, userId: string, status: claimStatus): Observable<ApiResponse<boolean>> {
        const body = { status }; // Create a JSON object for the request body

        return this.http.put<ApiResponse<boolean>>(`${environment.API_BASE_URL}/us/companyClaimRequest/${companyId}/${userId}/status`, body
      );
    }
}