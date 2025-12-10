import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@lib/services';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { storage } from '@lib/utils';
import { BehaviorSubject, Observable, catchError, filter, switchMap, take, throwError, timeout, TimeoutError } from 'rxjs';

let isRefreshing = false; // Flag to indicate if a refresh request is in progress
const refreshTokenSubject = new BehaviorSubject<string | null>(null); // Holds the new token for queued requests
const REFRESH_TOKEN_TIMEOUT = 10000; // 10 seconds timeout for refresh token request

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
            isRefreshing = false;
            refreshTokenSubject.next(null); // Signal failure to queued requests
            authService.logout(); // Logout if refresh token itself fails
            router.navigateByUrl('/auth/login');
            return throwError(() => error);
          }

          // Check if refreshToken exists before attempting refresh
          const refreshToken = storage.getItem('appSession')?.refreshToken;
          if (!refreshToken) {
            // No refresh token available, logout immediately
            authService.logout();
            router.navigateByUrl('/auth/login');
            return throwError(() => error);
          }

          if (!isRefreshing) {
            isRefreshing = true;
            refreshTokenSubject.next(null); // Reset token

            // Call refresh token API once
            return authService.refreshToken().pipe(
              timeout(REFRESH_TOKEN_TIMEOUT), // Add timeout to prevent hanging
              switchMap(tokenResponse => {
                if (tokenResponse.succeeded && tokenResponse.data) {
                  // Detect which storage type was used (localStorage or sessionStorage)
                  const storageType = localStorage.getItem('appSession') ? 'LocalStorage' : 'SessionStorage';
                  storage.setItem('appSession', {
                    accessToken: tokenResponse.data.accessToken,
                    refreshToken: tokenResponse.data.refreshToken,
                  }, { api: storageType });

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
                // Refresh failed - signal to queued requests and logout
                isRefreshing = false;
                refreshTokenSubject.next(null); // Signal failure to queued requests
                alertService.showMessage({
                  severity: 'error',
                  summary: 'Session Expired',
                  detail: 'Please log in again.',
                });
                authService.logout();
                router.navigateByUrl('/auth/login');
                return throwError(() => new Error('Token refresh failed - No data received.'));
              }),
              catchError(refreshError => {
                isRefreshing = false;
                refreshTokenSubject.next(null); // Signal failure to queued requests - this will unblock them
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
              timeout(REFRESH_TOKEN_TIMEOUT + 1000), // Add timeout to prevent infinite waiting
              switchMap(newToken => {
                if (!newToken) {
                  // Token is null, refresh must have failed
                  authService.logout();
                  router.navigateByUrl('/auth/login');
                  return throwError(() => new Error('Token refresh failed'));
                }
                // Retry the failed request with the new token
                return next(
                  req.clone({
                    setHeaders: {
                      Authorization: `Bearer ${newToken}`,
                    },
                  }),
                );
              }),
              catchError((waitError) => {
                // If waiting for token fails (e.g., timeout or refresh failed), logout
                // Check if refresh failed (isRefreshing is false and token is null)
                if (waitError instanceof TimeoutError || (!isRefreshing && refreshTokenSubject.value === null)) {
                  isRefreshing = false; // Reset flag
                  authService.logout();
                  router.navigateByUrl('/auth/login');
                }
                return throwError(() => waitError);
              }),
            );
          }
        }
      } else if (error.status > 400 && error.status !== 401) {
        message = 'You are not authorized to access this resource.';
      }

      alertService.showMessage({ severity: 'error', summary: '', detail: message });

      return throwError(() => error);
    }),
  );
};
