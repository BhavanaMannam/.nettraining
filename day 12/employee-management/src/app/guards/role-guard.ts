import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.spec';

export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const expectedRole = route.data['role'] as 'ADMIN' | 'EMPLOYEE';
  const currentRole = authService.getRole();

  if (currentRole === expectedRole) {
    return true;
  }
  return router.createUrlTree(['/unauthorized']);
};