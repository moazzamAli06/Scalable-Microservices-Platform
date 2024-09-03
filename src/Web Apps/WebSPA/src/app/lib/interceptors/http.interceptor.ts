import { HttpErrorResponse, HttpEvent, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { ErrorHandlerService } from '@lib/services/error-handler/error-handler.service';
import { Observable, catchError, throwError } from 'rxjs';

export const HttpInterceptorService: HttpInterceptorFn = (
  req: HttpRequest<any>,
  next: HttpHandlerFn,
): Observable<HttpEvent<any>> => {
  const alertService = inject(ErrorHandlerService);
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'An error occurred.';
      const type: 'error' | 'warning' = 'error';

      if (error.status === 0) {
        message = 'Network error. Please try again later.';
      } else if (error.status >= 500) {
        message = 'Server error. Please try again later.';
      } else if (error.status >= 400) {
        message = 'Username or password is incorrect.';
      }

      // Assuming you have an instance of AlertService here; you may need to handle this differently
      alertService.showAlert(message, type); // Adjust this to your use case

      return throwError(() => error);
    }),
  );
};
