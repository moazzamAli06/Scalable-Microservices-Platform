import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { storage } from '@lib/utils/storage/storage.utils';
import { BehaviorSubject, Observable } from 'rxjs';
import { AuthResponse, ForgetPasswordResponse, ForgotPassword, InterestResponse, Login } from '../../interfaces/auth.interface';

import { User } from '../../interfaces/user.interface';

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

  login(user: Login): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.API_BASE_URL}/auth/Account/login`, user);
  }

  resetPassword(model: ForgotPassword): Observable<ForgetPasswordResponse> {
    return this.http.post<ForgetPasswordResponse>(`${environment.API_BASE_URL}/auth/Account/forgot-password`,model);
  }

  logout(): void {
    storage.removeItem('appSession');
    this.isAuthenticated$.next(false);
  }
}
