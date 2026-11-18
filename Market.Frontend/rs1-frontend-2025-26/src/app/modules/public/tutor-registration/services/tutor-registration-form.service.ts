import { Injectable, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import {
  FormErrorMessage,
  getTutorFieldError,
  integer,
  maxTwoDecimals,
  notBlank,
  TUTOR_LIMITS,
  TUTOR_PHONE_PATTERN,
  TUTOR_USERNAME_PATTERN,
} from '../../../../core/validators/tutor-validation';
import { usernameAvailableValidator } from '../../../../core/validators/username-available.validator';

/** confirmPassword must equal password (frontend only; the register command has no confirm field). */
function confirmPasswordMatches(control: AbstractControl): ValidationErrors | null {
  const password = control.parent?.get('password')?.value;
  const confirm = control.value;
  if (!confirm) return null; // an empty value is reported by Validators.required
  return confirm === password ? null : { passwordMismatch: true };
}

/**
 * Creates the 3-step registration form. The validators match RegisterTutorCommandValidator
 * (TutorFieldsValidator + username + password); the limits come from core/validators/tutor-validation.ts.
 *
 * Step 1 `personal`, step 2 `professional`, step 3 `account`.
 * There is no photo (D26) and no role: the backend sets the role itself.
 */
@Injectable()
export class TutorRegistrationFormService {
  private fb = inject(FormBuilder);
  private usersApi = inject(UsersApiService);

  createForm(): FormGroup {
    const L = TUTOR_LIMITS;

    const form = this.fb.group({
      personal: this.fb.group({
        firstName: ['', [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
        lastName: ['', [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
        gender: ['', [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
        cityId: [null as number | null, [Validators.required, Validators.min(1)]],
        age: [null as number | null, [Validators.required, integer, Validators.min(L.minAge), Validators.max(L.maxAge)]],
        email: ['', [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)]],
        phoneNumber: [
          '',
          [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
        ],
      }),
      professional: this.fb.group({
        yearsOfExperience: [
          null as number | null,
          [Validators.required, integer, Validators.min(L.minYearsOfExperience), Validators.max(L.maxYearsOfExperience)],
        ],
        hourlyRate: [
          null as number | null,
          [Validators.required, Validators.min(L.minHourlyRate), Validators.max(L.maxHourlyRate), maxTwoDecimals],
        ],
        qualifications: ['', [Validators.required, notBlank, Validators.maxLength(L.qualificationsMaxLength)]],
        availability: ['', [Validators.required, notBlank, Validators.maxLength(L.availabilityMaxLength)]],
        policy: ['', [Validators.required, notBlank, Validators.maxLength(L.policyMaxLength)]],
        isLiveAvailable: [false],
      }),
      account: this.fb.group({
        username: [
          '',
          {
            validators: [
              Validators.required,
              notBlank,
              Validators.minLength(L.usernameMinLength),
              Validators.maxLength(L.usernameMaxLength),
              Validators.pattern(TUTOR_USERNAME_PATTERN),
            ],
            // Checklist #13: the availability check goes through UsersApiService.checkUsername.
            asyncValidators: [usernameAvailableValidator(this.usersApi)],
          },
        ],
        password: [
          '',
          [Validators.required, Validators.minLength(L.passwordMinLength), Validators.maxLength(L.passwordMaxLength)],
        ],
        confirmPassword: ['', [Validators.required, confirmPasswordMatches]],
      }),
    });

    // The confirm field depends on the password field: re-check it whenever the password changes.
    form.get('account.password')!.valueChanges.subscribe(() => {
      form.get('account.confirmPassword')!.updateValueAndValidity({ onlySelf: true });
    });

    return form;
  }

  /** Translation key (+ params) for the first error of a touched control, or null. `path` is e.g. 'personal.email'. */
  getError(form: FormGroup, path: string): FormErrorMessage | null {
    const name = path.split('.').pop() ?? path;
    return getTutorFieldError(form.get(path), name);
  }
}
