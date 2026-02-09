import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { ApiResponse } from '@lib/interfaces/apiResponse';

export interface AdminUser {
  id: string;
  name: string;
  email: string;
  advisorId: string | null;
  imageUrl?: string | null;
}

export interface PagedResponse<T> {
  data: T[];
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
}

export interface AdvisorOption {
  id: string;
  name: string;
  email: string;
}

@Injectable({
  providedIn: 'root',
})
export class AdminService {
  private readonly base = `${environment.API_BASE_URL}/agg/admin`;

  constructor(private http: HttpClient) {}

  getUsers(query: string | null, pageNumber: number, pageSize: number) {
    let params = new HttpParams()
      .set('pageNumber', String(pageNumber))
      .set('pageSize', String(pageSize));
    if (query != null && query.trim()) {
      params = params.set('query', query.trim());
    }
    return this.http.get<ApiResponse<PagedResponse<AdminUser>>>(`${this.base}/users`, { params });
  }

  getAdvisors() {
    return this.http.get<ApiResponse<AdvisorOption[]>>(`${this.base}/advisors`);
  }

  assignAdvisor(userId: string, advisorId: string) {
    return this.http.post<ApiResponse<unknown>>(`${this.base}/assign-advisor`, { userId, advisorId });
  }

  revokeAdvisor(userId: string) {
    return this.http.post<ApiResponse<unknown>>(`${this.base}/revoke-advisor`, { userId });
  }
}
