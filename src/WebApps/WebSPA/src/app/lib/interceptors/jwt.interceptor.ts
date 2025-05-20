import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { environment } from '@env/environment';
import { AuthService } from '@lib/services';
import { storage } from '@lib/utils';

/**
 * Interceptor that adds an Authorization header to requests that are authenticated and target the API URL.
 *
 * @param request The request object.
 * @param next The next interceptor in the chain.
 *
 * @returns The next Observable.
 */
export const jwtInterceptor: HttpInterceptorFn = (request, next) => {
  const isRequestAuthorized = request.url.startsWith(environment.API_BASE_URL); //authService.isAuthenticated &&
  const token = storage.getItem('appSession')?.accessToken;
  if (token && isRequestAuthorized && !request.url.includes('/auth/Account/refresh-token')) {
    const clonedRequest = request.clone({
      setHeaders: {
        // eslint-disable-next-line @typescript-eslint/naming-convention
        Authorization: `Bearer ${token}`,
      },
    });

    return next(clonedRequest);
  }

  return next(request);
};
