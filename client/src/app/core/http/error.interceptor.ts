import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../auth/auth.service';
import { ToastService } from './toast.service';
import { messageForStatus } from './error-message';

/** One place for cross-cutting HTTP failures: 401 goes to login, the rest show one message. */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const auth = inject(AuthService);
  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !req.url.endsWith('/me')) {
        auth.clear();
        void router.navigate(['/login']);
      } else {
        const message = messageForStatus(error.status);
        if (message) {
          toast.show(message);
        }
      }
      return throwError(() => error);
    }),
  );
};
