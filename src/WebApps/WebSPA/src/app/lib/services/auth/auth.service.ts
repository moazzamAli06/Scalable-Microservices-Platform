import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { storage } from '@lib/utils/storage/storage.utils';
import { BehaviorSubject, Observable } from 'rxjs';
import {
  AuthResponse,
  ForgetPasswordResponse,
  ForgotPassword,
  InterestResponse,
  Login,
  ResetPassword,
} from '../../interfaces/auth.interface';

import { User } from '../../interfaces/user.interface';
import { UserService } from '../user/user.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  isAuthenticated$ = new BehaviorSubject<boolean>(!!storage.getItem('appSession'));

  constructor(private http: HttpClient, private userService: UserService) {}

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

  login(user: Login): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.API_BASE_URL}/auth/Account/login`, user);
  }

  forgotPassword(model: ForgotPassword): Observable<ForgetPasswordResponse> {
    return this.http.post<ForgetPasswordResponse>(`${environment.API_BASE_URL}/auth/Account/forgot-password`, model);
  }

  refreshToken(): Observable<{ accessToken: string; refreshToken: string }> {
    const refreshToken = storage.getItem('appSession')?.refreshToken;
    const accessToken = storage.getItem('appSession')?.accessToken;
    return this.http.post<{ accessToken: string; refreshToken: string }>(
      `${environment.API_BASE_URL}/auth/Account/refresh-token`,
      {
        accessToken,
        refreshToken,
      },
    );
  }

  resetPassword(model: ResetPassword): Observable<ForgetPasswordResponse> {
    return this.http.post<ForgetPasswordResponse>(`${environment.API_BASE_URL}/auth/Account/reset-password`, model);
  }

  logout(): void {
    const sessionId = storage.getSessionId();
    storage.removeItem('appSession');
    storage.removeItem('userInfo');
    this.isAuthenticated$.next(false);
    this.userService.userSubject.next(null);
    this.http.post(`${environment.API_BASE_URL}/auth/Account/logout`, { SessionId: sessionId }).subscribe();
  }
}
