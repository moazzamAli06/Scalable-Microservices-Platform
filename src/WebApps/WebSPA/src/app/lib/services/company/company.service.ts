import { HttpClient ,HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { Company, Industry, Category, CompanyFilter, CompanyResponse } from '@lib/interfaces';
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

  filterCompanies(filter: CompanyFilter): Observable<CompanyResponse> {
    let params = new HttpParams();

    if (filter.categoryIds?.length) {
      filter.categoryIds.forEach(id => {
        params = params.append('categoryIds', id);
      });
    }
    if (filter.userId) {
      params = params.set('userId', filter.userId);
    }
    if (filter.industryIds?.length) {
      filter.industryIds.forEach(id => {
        params = params.append('industryIds', id);
      });
    }
    if (filter.investmentStage != null) {
      params = params.set('investmentStage', filter.investmentStage.toString());
    }
    if (filter.investmentSize != null) {
      params = params.set('investmentSize', filter.investmentSize.toString());
    }
    if (filter.investmentPreference != null) {
      params = params.set('investmentPreference', filter.investmentPreference.toString());
    }
    if (filter.searchQuery) {
      params = params.set('searchQuery', filter.searchQuery);
    }
    if (filter.pageNumber != null) {
      params = params.set('pageNumber', filter.pageNumber.toString());
    }
    if (filter.pageSize != null) {
      params = params.set('pageSize', filter.pageSize.toString());
    }
    if (filter.sortBy) {
      params = params.set('sortBy', filter.sortBy);
    }
    if (filter.onlyFavourites != null) {
      params = params.set('onlyFavourites', filter.onlyFavourites.toString());
    }

    return this.http.get<CompanyResponse>(
      `${environment.API_BASE_URL}/us/company/eco`,
      { params }
    );
  }
  favouriteCompany(companyId: string, userId: string, isFavourite: boolean): Observable<void> {
    return this.http.post<void>(`${environment.API_BASE_URL}/us/company/favourite`, { companyId, userId, isFavourite });
  }
  JoinCompany(companyId: string, userId: string): Observable<void> {
    const associatedUserType = 1;
    return this.http.post<void>(`${environment.API_BASE_URL}/us/associatedUser`, { companyId, userId, associatedUserType });
  }
  RemoveCompany(companyId: string): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${environment.API_BASE_URL}/us/company/${companyId}`);
  }
}
