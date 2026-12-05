import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Token } from '../services/token';

export const authGuard: CanActivateFn = (route, state) => {

  const tokenService = inject(Token);
  const router = inject(Router);

  const isTokenAvailable = tokenService.getToken();
  const role = tokenService.getRole();

  if (isTokenAvailable && role === 'Admin') {
    return true;
  }

  alert('Please login as Admin');

  return router.createUrlTree(['/User-login']);
};