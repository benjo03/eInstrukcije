import { AbstractControl, ValidationErrors } from '@angular/forms';

/**
 * Tutor limits and validators shared by the admin edit dialog, the public registration and the own profile.
 * Copied once from the backend (TutorEntity.Constraints, MarketUserEntity.Constraints, TutorFieldsValidator,
 * RegisterTutorCommandValidator). Change a limit here and every tutor form follows.
 */
export const TUTOR_LIMITS = {
  nameMaxLength: 100,
  emailMaxLength: 200,
  genderMaxLength: 20,
  phoneMaxLength: 30,
  minAge: 14,
  maxAge: 100,
  qualificationsMaxLength: 500,
  availabilityMaxLength: 300,
  policyMaxLength: 300,
  minYearsOfExperience: 0,
  maxYearsOfExperience: 60,
  minHourlyRate: 0.01,
  maxHourlyRate: 1000,
  usernameMinLength: 3,
  usernameMaxLength: 50,
  passwordMinLength: 6,
  passwordMaxLength: 100,
} as const;

/** Same pattern as TutorFieldsValidator.PhoneRegex: 0xx xxx xxx(x) or +387 xx xxx xxx(x), spaces optional. */
export const TUTOR_PHONE_PATTERN = /^(0\d{2}\s?\d{3}\s?\d{3,4})$|^(\+387\s?\d{2}\s?\d{3}\s?\d{3,4})$/;

/** Same pattern as TutorFieldsValidator.UsernamePattern. */
export const TUTOR_USERNAME_PATTERN = /^[A-Za-z0-9._-]+$/;

/** Gender options (the backend field is a free string, max 20; these are the values the old registration form used). */
export interface TutorGenderOption {
  value: string;
  labelKey: string;
}

export const TUTOR_GENDERS: readonly TutorGenderOption[] = [
  { value: 'Muški', labelKey: 'TUTORS.GENDERS.MALE' },
  { value: 'Ženski', labelKey: 'TUTORS.GENDERS.FEMALE' },
];

export interface FormErrorMessage {
  key: string;
  params?: Record<string, unknown>;
}

/** The backend uses NotEmpty, which also rejects whitespace-only text. */
export function notBlank(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  return typeof value === 'string' && value.trim() === '' ? { required: true } : null;
}

/** Whole number (the backend field is an int). Empty values are left to Validators.required. */
export function integer(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (value === null || value === undefined || value === '') return null;
  return Number.isInteger(Number(value)) ? null : { integer: true };
}

/** At most 2 decimal places (backend: PrecisionScale(10, 2)). */
export function maxTwoDecimals(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (value === null || value === undefined || value === '') return null;
  return /^\d+(\.\d{1,2})?$/.test(String(value)) ? null : { decimals: { max: 2 } };
}

/**
 * Translation key (+ params) for the first error of a touched control, or null.
 * Shared by the admin edit dialog and the public registration. `controlName` only picks the
 * phone / username specific texts for the `pattern` error.
 */
export function getTutorFieldError(control: AbstractControl | null, controlName: string): FormErrorMessage | null {
  if (!control || !control.errors || !control.touched) {
    return null;
  }

  const errors = control.errors;
  if (errors['required']) {
    return { key: 'VALIDATION.REQUIRED' };
  }
  if (errors['email']) {
    return { key: 'VALIDATION.EMAIL' };
  }
  if (errors['usernameTaken']) {
    return { key: 'TUTOR_REGISTRATION.VALIDATION.USERNAME_TAKEN' };
  }
  if (errors['passwordMismatch']) {
    return { key: 'VALIDATION.PASSWORD_MATCH' };
  }
  if (errors['pattern']) {
    if (controlName === 'phoneNumber') return { key: 'VALIDATION.PHONE' };
    if (controlName === 'username') return { key: 'TUTOR_REGISTRATION.VALIDATION.USERNAME_PATTERN' };
    return { key: 'VALIDATION.PATTERN' };
  }
  if (errors['minlength']) {
    return { key: 'VALIDATION.MIN_LENGTH', params: { min: errors['minlength'].requiredLength } };
  }
  if (errors['maxlength']) {
    return { key: 'VALIDATION.MAX_LENGTH', params: { max: errors['maxlength'].requiredLength } };
  }
  if (errors['integer']) {
    return { key: 'VALIDATION.INTEGER' };
  }
  if (errors['decimals']) {
    return { key: 'TUTORS.VALIDATION.DECIMALS', params: { max: errors['decimals'].max } };
  }
  if (errors['min']) {
    return { key: 'VALIDATION.MIN_VALUE', params: { min: errors['min'].min } };
  }
  if (errors['max']) {
    return { key: 'VALIDATION.MAX_VALUE', params: { max: errors['max'].max } };
  }
  return { key: 'VALIDATION.CUSTOM' };
}
