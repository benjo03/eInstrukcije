import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { catchError, map, Observable, of, switchMap, timer } from 'rxjs';
import { UsersApiService } from '../../api-services/users/users-api.service';

/**
 * Async validator: is the username free? Calls GET /Users/check-username (anonymous).
 * Sets the error { usernameTaken: true } when it is not.
 *
 * - Angular runs async validators only when the sync validators pass, and it cancels the pending
 *   check when the value changes, so the timer below is a debounce (one request per pause in typing).
 * - If the check itself fails (network, 500) the validator stays silent: the register endpoint answers 409
 *   for a duplicate anyway, and that message is shown.
 * - excludeUsername: the current username of the logged-in user (own profile), which is always "free" for them.
 *
 * No password check exists anywhere in the app (professor item 2).
 */
export function usernameAvailableValidator(
  usersApi: UsersApiService,
  excludeUsername?: () => string | null | undefined
): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const username = String(control.value ?? '').trim();
    if (!username) {
      return of(null);
    }
    if (excludeUsername && excludeUsername()?.toLowerCase() === username.toLowerCase()) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => usersApi.checkUsername({ username })),
      map((result) => (result.isAvailable ? null : { usernameTaken: true })),
      catchError(() => of(null))
    );
  };
}
