import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@lib/services';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { BehaviorSubject, Observable, catchError, switchMap, throwError } from 'rxjs';

let isRefreshing = false; // Flag to indicate if a refresh request is in progress
const refreshTokenSubject = new BehaviorSubject<string | null>(null); // To share the new token with retrying requests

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
      // const type: 'error' | 'warning' = 'error';

      if (error.status === 0) {
        message = 'Network error. Please try again later.';
      } else if (error.status >= 500) {
        message = 'Server error. Please try again later.';
      } else if (error.status === 409) {
        message = 'User already exists. Please try again with a different email address.';
      } else if (error.status === 401) {
        if (!req.url.includes('/auth/Account/refresh-token')) {
          if (!isRefreshing) {
            isRefreshing = true;
            refreshTokenSubject.next(null); // Reset token

            // Call the refresh token API
            return authService.refreshToken().pipe(
              switchMap(tokenResponse => {
                isRefreshing = false;
                refreshTokenSubject.next(tokenResponse.accessToken); // Share the new token

                // Retry the original request with the new token
                const clonedRequest = req.clone({
                  setHeaders: {
                    Authorization: `Bearer ${tokenResponse.accessToken}`,
                  },
                });
                return next(clonedRequest);
              }),
              catchError(refreshError => {
                isRefreshing = false;
                alertService.showMessage({
                  severity: 'error',
                  summary: 'Session Expired',
                  detail: 'Please log in again.',
                });
                authService.logout(); // Handle logout
                router.navigateByUrl('/auth/login');
                return throwError(() => refreshError);
              }),
            );
          } else {
            // If a refresh is already in progress, wait for it to complete
            return refreshTokenSubject.pipe(
              switchMap(newToken => {
                if (newToken) {
                  const clonedRequest = req.clone({
                    setHeaders: {
                      Authorization: `Bearer ${newToken}`,
                    },
                  });
                  return next(clonedRequest);
                }
                return throwError(() => error);
              }),
            );
          }
        }
        if (error.url?.includes('auth/Account/login')) {
          message = 'Username or password is incorrect.';
        } else {
          message = 'You are not authorized to access this resource.';
        }
      } else if (error.status >= 400 && error.status !== 401) {
        message = 'You are not authorized to access this resource.';
      }

      // Assuming you have an instance of AlertService here; you may need to handle this differently
      alertService.showMessage({ severity: 'error', summary: '', detail: message });

      return throwError(() => error);
    }),
  );
};
