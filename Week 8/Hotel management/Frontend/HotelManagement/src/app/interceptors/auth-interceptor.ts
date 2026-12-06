
import { inject } from '@angular/core';

import {
  HttpInterceptorFn,
  HttpErrorResponse,
  HttpContextToken
} from '@angular/common/http';

import { Router } from '@angular/router';

import { Auth } from '../services/admin/auth';
import { Token } from '../services/token';

import {
  BehaviorSubject,
  catchError,
  filter,
  finalize,
  switchMap,
  take,
  throwError
} from 'rxjs';

// Prevent the same request from triggering repeated refresh attempts
const RETRIED = new HttpContextToken<boolean>(() => false);

let isRefreshing = false;

const refreshTokenSubject =
  new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const tokenService = inject(Token);
  const authService = inject(Auth);
  const router = inject(Router);

  console.log('Interceptor triggered:', req.url);

  // Skip login, refresh and logout requests
  if (
    req.url.includes('/User-login') ||
    req.url.includes('/login') ||
    req.url.includes('/refresh') ||
    req.url.includes('/logout')
  ) {
    return next(req);
  }

  // Get access token
  const accessToken = tokenService.getToken();

  // Attach access token
  const authReq = accessToken
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`
        }
      })
    : req;

  return next(authReq).pipe(

    catchError((error: HttpErrorResponse) => {

      console.log('401 HANDLER EXECUTED');
      console.log('Status:', error.status);

      // Handle only 401 responses
      if (error.status !== 401 || req.context.get(RETRIED)) {
        return throwError(() => error);
      }

      // Get refresh token
      const refreshToken = tokenService.getRefreshToken();

      console.log('Refresh token exists:', !!refreshToken);

      if (!refreshToken) {

        tokenService.clearSession();
        router.navigate(['/User-login']);

        return throwError(() => error);
      }

      // If refresh is already running, wait for its result
      if (isRefreshing) {

        return refreshTokenSubject.pipe(

          filter((token): token is string => token !== null),

          take(1),

          switchMap(newToken => {

            const retryRequest = req.clone({
              context: req.context.set(RETRIED, true),

              setHeaders: {
                Authorization: `Bearer ${newToken}`
              }
            });

            return next(retryRequest);
          })
        );
      }

      // Start refresh process
      isRefreshing = true;

      refreshTokenSubject.next(null);

      console.log('CALLING REFRESH API');

      return authService.refreshToken(refreshToken).pipe(

        switchMap(response => {

          console.log('REFRESH SUCCESS');

          // Save new tokens
          tokenService.saveSession(response);

          // Notify waiting requests
          refreshTokenSubject.next(response.accessToken);

          // Retry original failed request
          const retryRequest = req.clone({
            context: req.context.set(RETRIED, true),

            setHeaders: {
              Authorization: `Bearer ${response.accessToken}`
            }
          });

          return next(retryRequest);
        }),

        catchError(refreshError => {

          console.error('REFRESH FAILED:', refreshError);

          tokenService.clearSession();

          // Release requests waiting for a refresh result
          refreshTokenSubject.next(null);

          router.navigate(['/User-login']);

          return throwError(() => refreshError);
        }),

        finalize(() => {

          isRefreshing = false;

        })
      );
    })
  );
};
