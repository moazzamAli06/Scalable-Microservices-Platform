import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import {
  InterestResponse,
  UserInterestResponse,
  UserProfile,
  UserProfileResponse,
} from '@lib/interfaces';
import { ApiResponse } from '@lib/interfaces/apiResponse';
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

  getUserProfileInfo(userId: string): Observable<ApiResponse<UserProfile>> {
    return this.http.get<ApiResponse<UserProfile>>(`${environment.API_BASE_URL}/us/user/${userId}`);
  }

  getUserProfile(userId: string): Observable<UserProfileResponse> {
    // If user data is already cached, return it as an Observable
    if (this.userSubject.value) {
      return of(this.userSubject.value);
    } else {
      // Otherwise, fetch data from the API and cache it
      return this.http.get<UserProfileResponse>(`${environment.API_BASE_URL}/agg/userprofile/${userId}`).pipe(
        tap(userData => this.userSubject.next(userData)), // Cache data
        catchError(error => {
          console.error('Error fetching user profile:', error);
          return of(null as unknown as UserProfileResponse); // Fallback in case of error
        }),
      );
    }
  }
}
