import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { storage } from '@lib/utils/storage/storage.utils';
import { BehaviorSubject, Observable } from 'rxjs';
import {
  AuthResponse,
  ForgetPasswordResponse,
  InterestResponse,
  Login,
  UserInterestResponse,
} from '../../interfaces/auth.interface';

import { User, UserProfile, UserProfileResponse } from '../../interfaces/user.interface';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  isAuthenticated$ = new BehaviorSubject<boolean>(!!storage.getItem('appSession'));

  constructor(private http: HttpClient) {}

  get isAuthenticated(): boolean {
    return this.isAuthenticated$.getValue();
  }

  register(userData: User): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.API_BASE_URL}/auth/Account/register`, userData);
  }

  getInterests(): Observable<InterestResponse> {
    // TODO: need to fix this hard coded query parameters here. BE should send all active interests without pagination
    return this.http.get<InterestResponse>(`${environment.API_BASE_URL}/us/Interest?pageNumber=1&pageSize=100`);
  }

  saveUserInterests(userId: string, userInterests: string[]): Observable<InterestResponse> {
    return this.http.put<InterestResponse>(
      `${environment.API_BASE_URL}/us/UserInterest/${userId}/interests`,
      userInterests,
    );
  }

  getUserInterests(userId: string): Observable<UserInterestResponse> {
    return this.http.get<UserInterestResponse>(`${environment.API_BASE_URL}/us/UserInterest/user/${userId}`);
  }

  login(user: Login): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.API_BASE_URL}/auth/Account/login`, user);
  }

  resetPassword(email: { email: string }): Observable<ForgetPasswordResponse> {
    return this.http.post<ForgetPasswordResponse>(`${environment.API_BASE_URL}/auth/Account/forgot-password`, email);
  }

  logout(): void {
    storage.removeItem('appSession');
    this.isAuthenticated$.next(false);
  }

  updateProfile(userId: string, profile: UserProfile): Observable<UserProfileResponse> {
    return this.http.put<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/${userId}`, profile);
  }

  getUserProfile(userId: string): Observable<UserProfileResponse> {
    return this.http.get<UserProfileResponse>(`${environment.API_BASE_URL}/us/User/${userId}`);
  }
}
