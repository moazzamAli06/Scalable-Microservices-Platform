import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { Company, Industry, Category } from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class CompanyService {
  constructor(private http: HttpClient) {}

  getIndustries(): Observable<ApiResponse<Industry[]>> {
    return this.http.get<ApiResponse<Industry[]>>(`${environment.API_BASE_URL}/us/Industry?pageNumber=1&pageSize=1000`);
  }

  getCompanyByCvrNumber(cvrNumber: string): Observable<ApiResponse<Company>> {
    return this.http.get<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company/verify-cvr/${cvrNumber}`);
  }

  getCompany(companyId: string, userId: string): Observable<ApiResponse<Company>> {
    return this.http.get<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company/${companyId}/userId/${userId}`);
  }

  createCompany(company: Company): Observable<ApiResponse<Company>> {
    return this.http.post<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company`, company);
  }

  updateCompany(company: Company): Observable<ApiResponse<Company>> {
    return this.http.put<ApiResponse<Company>>(`${environment.API_BASE_URL}/us/company/${company.id}`, company);
  }

  updateProfileWithImage(companyId: string, file: File): Observable<ApiResponse<Company>> {
    const formData = new FormData();

    // Append profile data to the FormData object
    formData.append('companyId', companyId);
    // Append the image file
    if (file) {
      formData.append('image', file, file.name);
    }

    return this.http.post<ApiResponse<Company>>(
      `${environment.API_BASE_URL}/us/company/updateprofileimage/${companyId}`,
      formData,
    );
  }

  removeProfileImage(companyId: string): Observable<ApiResponse<Company>> {
    return this.http.delete<ApiResponse<Company>>(
      `${environment.API_BASE_URL}/us/company/removeprofileimage/${companyId}`,
    );
  }
}
