/* eslint-disable indent */
import { HttpErrorResponse, HttpInterceptorFn, HttpStatusCode } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@lib/services';
import { throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

/**
 * Interceptor that handles server errors.
 *
 * @param request The request object.
 * @param next The next interceptor in the chain.
 *
 * @returns The next Observable.
 */
export const serverErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  return next(request).pipe(
    catchError((error: HttpErrorResponse) => {
      switch (error.status) {
        // commented this section because it is forcing the user to logout while refreshing the token
        // case HttpStatusCode.Unauthorized:
        case HttpStatusCode.Forbidden:
          authService.logout();
          router.navigateByUrl('/auth/login');
          break;
        case HttpStatusCode.NotFound:
          // Handle 404 errors
          router.navigateByUrl('/not-found');
          break;
        case HttpStatusCode.InternalServerError:
          // Handle 500 errors
          console.error('Internal Server Error:', error.message);
          break;
        default:
          console.error(`Unhandled Error: ${error.message}`);
          break;
      }

      return throwError(() => error);
    }),
  );
};
