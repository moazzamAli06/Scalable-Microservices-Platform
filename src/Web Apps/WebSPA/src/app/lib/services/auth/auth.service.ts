import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '@env/environment';
import { storage } from '@lib/utils/storage/storage.utils';
import { BehaviorSubject, Observable } from 'rxjs';
import { AuthResponse, Login } from '../../interfaces/auth.interface';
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

  login(user: Login): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.API_BASE_URL}/auth/Account/login`, user);
  }

  logout(): void {
    storage.removeItem('appSession');
    this.isAuthenticated$.next(false);
  }
}
