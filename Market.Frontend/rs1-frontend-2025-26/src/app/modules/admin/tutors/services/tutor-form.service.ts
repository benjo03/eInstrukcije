import { Injectable, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ListTutorsQueryDto } from '../../../../api-services/tutors/tutors-api.model';
import {
  FormErrorMessage,
  getTutorFieldError,
  integer,
  maxTwoDecimals,
  notBlank,
  TUTOR_LIMITS,
  TUTOR_PHONE_PATTERN,
} from '../../../../core/validators/tutor-validation';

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
    return getTutorFieldError(form.get(controlName), controlName);
  }
}
