import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import {
  Company,
  Industory,
  InterestResponse,
  UserInterestResponse
} from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { BehaviorSubject, catchError, Observable, of, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class CompanyService {

  constructor(private http: HttpClient) {}

  getIndustories(): Observable<ApiResponse<Industory[]>> {
    return this.http.get<ApiResponse<Industory[]>>(`${environment.API_BASE_URL}/us/Industry?pageNumber=1&pageSize=1000`);
    // /Industry?pageNumber=1&pageSize=50
  }

  getCompany(companyId: string): Observable<ApiResponse<Company>> {
    return this.http.get<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company/${companyId}`);
  }

  createCompany(company: Company): Observable<ApiResponse<Company>> {
    return this.http.post<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company`, company);
  }

  updateCompany(company: Company): Observable<ApiResponse<Company>> {
    return this.http.put<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company/${company.id}`, company);
  }
}
