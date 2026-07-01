import { inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);

  if (auth.hasValidToken()) {
    auth.isAuthenticated.set(true);
    return true;
  }

  auth.authorize();
  return false;
};
