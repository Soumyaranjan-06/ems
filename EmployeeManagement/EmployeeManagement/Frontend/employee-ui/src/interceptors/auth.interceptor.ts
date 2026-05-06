import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const token = authService.getToken();

  console.log('🔐 Auth Interceptor - URL:', req.url);
  console.log('🔐 Token exists:', !!token);
  if (token) {
    console.log('🔐 Token (first 20 chars):', token.substring(0, 20) + '...');
  }

  // Clone the request and add the authorization header if token exists
  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    console.log('🔐 Authorization header added');
    return next(clonedRequest);
  }

  console.log('⚠️ No token found - request sent without Authorization header');
  return next(req);
};
