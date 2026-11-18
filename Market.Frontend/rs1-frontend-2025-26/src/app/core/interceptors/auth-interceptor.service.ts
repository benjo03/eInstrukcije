import {
    HttpInterceptorFn,
    HttpErrorResponse,
    HttpRequest,
    HttpHandlerFn
} from '@angular/common/http';
import { inject } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, shareReplay, switchMap } from 'rxjs/operators';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { RefreshTokenCommandDto } from '../../api-services/auth/auth-api.model';

// One shared refresh call for all simultaneous 401s (null = no refresh running).
let sharedRefresh$: Observable<RefreshTokenCommandDto> | null = null;

/** Refresh failures that mean "the session is over" (backend answers 409 for an invalid, expired or revoked token). */
const SESSION_ENDING_STATUSES = [400, 401, 409];

/**
 * HTTP interceptor that:
 * 1. Adds Authorization header with access token
 * 2. Handles 401 errors by refreshing token (one shared refresh)
 * 3. Retries the failed request once with the new token
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const auth = inject(AuthFacadeService);

    // 1) Skip only the anonymous auth endpoints (login/refresh/logout); /Auth/me needs the Bearer token
    if (isAuthEndpoint(req.url)) {
        return next(req);
    }

    // 2) Add Authorization header if token exists
    const accessToken = auth.getAccessToken();
    let authReq = req;

    if (accessToken) {
        authReq = req.clone({
            setHeaders: {
                Authorization: `Bearer ${accessToken}`
            }
        });
    }

    // 3) Handle 401 → refresh → retry
    return next(authReq).pipe(
        catchError((err) => {
            if (err instanceof HttpErrorResponse && err.status === 401) {
                return handle401Error(authReq, next, auth);
            }
            return throwError(() => err);
        })
    );
};

/**
 * Check if URL is an anonymous auth endpoint (login/refresh/logout) that must not get a token.
 */
function isAuthEndpoint(url: string): boolean {
    return ['/Auth/login', '/Auth/refresh', '/Auth/logout'].some((p) => url.includes(p));
}

/**
 * Handle 401 error by refreshing token and retrying request once.
 * - catchError wraps ONLY the refresh call.
 * - The retried request is outside it, so its errors reach the caller untouched.
 * - The retry is not passed through handle401Error again, so there is no loop.
 */
function handle401Error(
    req: HttpRequest<unknown>,
    next: HttpHandlerFn,
    auth: AuthFacadeService
): Observable<any> {
    const refreshToken = auth.getRefreshToken();

    // No refresh token → redirect to login
    if (!refreshToken) {
        auth.redirectToLogin();
        return throwError(() => new Error('No refresh token'));
    }

    // Start the refresh only if none is running; every waiting request subscribes to the same one.
    if (!sharedRefresh$) {
        sharedRefresh$ = auth.refresh({ refreshToken, fingerprint: null }).pipe(
            catchError((error) => {
                // Runs once (shared). Only a rejected refresh token ends the session;
                // network errors and 5xx keep the user logged in.
                if (error instanceof HttpErrorResponse && SESSION_ENDING_STATUSES.includes(error.status)) {
                    auth.redirectToLogin();
                }
                return throwError(() => error);
            }),
            finalize(() => {
                sharedRefresh$ = null;
            }),
            shareReplay({ bufferSize: 1, refCount: false })
        );
    }

    return sharedRefresh$.pipe(
        // Refresh failed → the error goes to every waiting request (nothing hangs).
        // Refresh succeeded → retry with the new token; errors of this retry are not caught here.
        switchMap((res) =>
            next(req.clone({ setHeaders: { Authorization: `Bearer ${res.accessToken}` } }))
        )
    );
}
