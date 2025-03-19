import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { RefreshTokenResponse } from '@lib/interfaces';
import { AuthService } from '@lib/services';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { storage } from '@lib/utils';
import { BehaviorSubject, Observable, catchError, filter, switchMap, take, throwError } from 'rxjs';

let isRefreshing = false; // Flag to indicate if a refresh request is in progress
const refreshTokenSubject = new BehaviorSubject<string | null>(null); // Holds the new token for queued requests

export const HttpInterceptorService: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn,
): Observable<HttpEvent<any>> => {
  const alertService = inject(ErrorHandlerService);
  const authService = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'An error occurred.';

      if (error.status === 0) {
        message = 'Network error. Please try again later.';
      } else if (error.status >= 500) {
        message = 'Server error. Please try again later.';
      } else if (error.status === 409) {
        message = 'User already exists. Please try again with a different email address.';
      } else if (error.status === 401) {
        if (req.url.includes('/auth/Account/login')) {
          message = 'Username or password is incorrect.';
        } else {
          // Prevent infinite loop for refresh-token API call
          if (req.url.includes('/auth/Account/refresh-token')) {
            authService.logout(); // Logout if refresh token itself fails
            router.navigateByUrl('/auth/login');
            return throwError(() => error);
          }

          if (!isRefreshing) {
            isRefreshing = true;
            refreshTokenSubject.next(null); // Reset token

            // Call refresh token API once
            return authService.refreshToken().pipe(
              switchMap(tokenResponse => {
                if (tokenResponse.succeeded && tokenResponse.data) {
                  storage.setItem('appSession', {
                    accessToken: tokenResponse.data.accessToken,
                    refreshToken: tokenResponse.data.refreshToken,
                  });

                  isRefreshing = false;
                  refreshTokenSubject.next(tokenResponse.data.accessToken); // Share the new token with all queued requests

                  // Retry the original request with the new token
                  return next(
                    req.clone({
                      setHeaders: {
                        Authorization: `Bearer ${tokenResponse.data.accessToken}`,
                      },
                    }),
                  );
                }
                return throwError(() => new Error('Token refresh failed - No data received.'));
              }),
              catchError(refreshError => {
                isRefreshing = false;
                refreshTokenSubject.next(null); // Clear token subject to prevent retries
                alertService.showMessage({
                  severity: 'error',
                  summary: 'Session Expired',
                  detail: 'Please log in again.',
                });
                authService.logout();
                router.navigateByUrl('/auth/login');
                return throwError(() => refreshError);
              }),
            );
          } else {
            // If refresh is already in progress, wait for it to complete
            return refreshTokenSubject.pipe(
              filter(token => token !== null), // Wait until a new token is available
              take(1), // Take only one emission
              switchMap(newToken => {
                // Retry the failed request with the new token
                return next(
                  req.clone({
                    setHeaders: {
                      Authorization: `Bearer ${newToken}`,
                    },
                  }),
                );
              }),
            );
          }
        }
      } else if (error.status >= 400 && error.status !== 401) {
        message = 'You are not authorized to access this resource.';
      }

      alertService.showMessage({ severity: 'error', summary: '', detail: message });

      return throwError(() => error);
    }),
  );
};
