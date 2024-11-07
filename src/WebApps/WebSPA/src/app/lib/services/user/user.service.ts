import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import {
  Company,
  CompanyResponse,
  IndustoryResponse,
  InterestResponse,
  UserInterestResponse,
  UserProfile,
  UserProfileResponse,
} from '@lib/interfaces';
import { BehaviorSubject, catchError, Observable, of, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private userSubject = new BehaviorSubject<UserProfileResponse | null>(null);
  user$ = this.userSubject.asObservable();
  constructor(private http: HttpClient) {}

  saveUserInterests(userId: string, userInterests: string[]): Observable<InterestResponse> {
    return this.http.put<InterestResponse>(
      `${environment.API_BASE_URL}/us/UserInterest/${userId}/interests`,
      userInterests,
    );
  }

  getUserInterests(userId: string): Observable<UserInterestResponse> {
    return this.http.get<UserInterestResponse>(`${environment.API_BASE_URL}/us/UserInterest/user/${userId}`);
  }

  updateProfile(userId: string, profile: UserProfile): Observable<UserProfileResponse> {
    const _profile = {
      ...profile,
      id: userId,
    };
    return this.http.put<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/${userId}`, _profile);
  }

  getUserProfile(userId: string): Observable<UserProfileResponse> {
    // If user data is already cached, return it as an Observable
    if (this.userSubject.value) {
      return of(this.userSubject.value);
    } else {
      // Otherwise, fetch data from the API and cache it
      return this.http.get<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/${userId}`).pipe(
        tap(userData => this.userSubject.next(userData)), // Cache data
        catchError(error => {
          console.error('Error fetching user profile:', error);
          return of(null as unknown as UserProfileResponse); // Fallback in case of error
        }),
      );
    }
  }

  getIndustories(): Observable<IndustoryResponse> {
    return this.http.get<IndustoryResponse>(`${environment.API_BASE_URL}/us/Industry?pageNumber=1&pageSize=1000`);
    // /Industry?pageNumber=1&pageSize=50
  }

  createCompany(company: Company): Observable<CompanyResponse> {
    return this.http.post<CompanyResponse>(`${environment.API_BASE_URL}/us/company`, company);
  }
}
