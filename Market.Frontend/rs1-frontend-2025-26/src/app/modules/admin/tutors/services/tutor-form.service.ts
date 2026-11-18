import { Injectable, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { ListTutorsQueryDto } from '../../../../api-services/tutors/tutors-api.model';

/**
 * Limits copied from the backend (TutorEntity.Constraints, MarketUserEntity.Constraints, TutorFieldsValidator).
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
} as const;

/** Same pattern as TutorFieldsValidator.PhoneRegex: 0xx xxx xxx(x) or +387 xx xxx xxx(x), spaces optional. */
export const TUTOR_PHONE_PATTERN = /^(0\d{2}\s?\d{3}\s?\d{3,4})$|^(\+387\s?\d{2}\s?\d{3}\s?\d{3,4})$/;

export interface FormErrorMessage {
  key: string;
  params?: Record<string, unknown>;
}

/** The backend uses NotEmpty, which also rejects whitespace-only text. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  return typeof value === 'string' && value.trim() === '' ? { required: true } : null;
}

/** Whole number (the backend field is an int). Empty values are left to Validators.required. */
function integer(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (value === null || value === undefined || value === '') return null;
  return Number.isInteger(Number(value)) ? null : { integer: true };
}

/** At most 2 decimal places (backend: PrecisionScale(10, 2)). */
function maxTwoDecimals(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (value === null || value === undefined || value === '') return null;
  return /^\d+(\.\d{1,2})?$/.test(String(value)) ? null : { decimals: { max: 2 } };
}

/**
 * Creates the edit form for tutors (admin). Validators match TutorFieldsValidator in the backend.
 * Username and password are not part of the admin update (UpdateTutorCommand has neither).
 */
@Injectable()
export class TutorFormService {
  private fb = inject(FormBuilder);

  createTutorForm(tutor: ListTutorsQueryDto): FormGroup {
    const L = TUTOR_LIMITS;

    return this.fb.group({
      firstName: [tutor.firstName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      lastName: [tutor.lastName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      email: [
        tutor.email,
        [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)],
      ],
      gender: [tutor.gender ?? null, [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
      age: [tutor.age ?? null, [Validators.required, integer, Validators.min(L.minAge), Validators.max(L.maxAge)]],
      phoneNumber: [
        tutor.phoneNumber ?? '',
        [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
      ],
      cityId: [tutor.cityId ?? null, [Validators.required, Validators.min(1)]],
      qualifications: [
        tutor.qualifications,
        [Validators.required, notBlank, Validators.maxLength(L.qualificationsMaxLength)],
      ],
      yearsOfExperience: [
        tutor.yearsOfExperience,
        [Validators.required, integer, Validators.min(L.minYearsOfExperience), Validators.max(L.maxYearsOfExperience)],
      ],
      availability: [
        tutor.availability,
        [Validators.required, notBlank, Validators.maxLength(L.availabilityMaxLength)],
      ],
      policy: [tutor.policy, [Validators.required, notBlank, Validators.maxLength(L.policyMaxLength)]],
      hourlyRate: [
        tutor.hourlyRate,
        [Validators.required, Validators.min(L.minHourlyRate), Validators.max(L.maxHourlyRate), maxTwoDecimals],
      ],
      isLiveAvailable: [tutor.isLiveAvailable],
    });
  }

  /** Translation key (+ params) for the first error of a touched control, or null. */
  getError(form: FormGroup, controlName: string): FormErrorMessage | null {
    const control = form.get(controlName);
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
    if (errors['pattern']) {
      return { key: controlName === 'phoneNumber' ? 'VALIDATION.PHONE' : 'VALIDATION.PATTERN' };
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
}
