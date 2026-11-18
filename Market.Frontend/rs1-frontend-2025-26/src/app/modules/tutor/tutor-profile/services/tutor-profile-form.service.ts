import { Injectable, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GetMyTutorProfileQueryDto } from '../../../../api-services/tutors/tutors-api.model';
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

/**
 * Creates the own-profile form. The validators match UpdateMyTutorProfileCommandValidator
 * (TutorFieldsValidator + username rules; there is no password in this command).
 */
@Injectable()
export class TutorProfileFormService {
  private fb = inject(FormBuilder);
  private usersApi = inject(UsersApiService);

  /** The username that is saved right now. It is always "free" for its owner (checklist #13). */
  ownUsername = '';

  createForm(profile: GetMyTutorProfileQueryDto): FormGroup {
    const L = TUTOR_LIMITS;
    this.ownUsername = profile.username;

    return this.fb.group({
      firstName: [profile.firstName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      lastName: [profile.lastName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      username: [
        profile.username,
        {
          validators: [
            Validators.required,
            notBlank,
            Validators.minLength(L.usernameMinLength),
            Validators.maxLength(L.usernameMaxLength),
            Validators.pattern(TUTOR_USERNAME_PATTERN),
          ],
          // The tutor's own current username is not reported as taken.
          asyncValidators: [usernameAvailableValidator(this.usersApi, () => this.ownUsername)],
        },
      ],
      email: [
        profile.email,
        [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)],
      ],
      gender: [profile.gender ?? null, [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
      age: [profile.age ?? null, [Validators.required, integer, Validators.min(L.minAge), Validators.max(L.maxAge)]],
      phoneNumber: [
        profile.phoneNumber ?? '',
        [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
      ],
      cityId: [profile.cityId ?? null, [Validators.required, Validators.min(1)]],
      qualifications: [
        profile.qualifications,
        [Validators.required, notBlank, Validators.maxLength(L.qualificationsMaxLength)],
      ],
      yearsOfExperience: [
        profile.yearsOfExperience,
        [Validators.required, integer, Validators.min(L.minYearsOfExperience), Validators.max(L.maxYearsOfExperience)],
      ],
      availability: [profile.availability, [Validators.required, notBlank, Validators.maxLength(L.availabilityMaxLength)]],
      policy: [profile.policy, [Validators.required, notBlank, Validators.maxLength(L.policyMaxLength)]],
      hourlyRate: [
        profile.hourlyRate,
        [Validators.required, Validators.min(L.minHourlyRate), Validators.max(L.maxHourlyRate), maxTwoDecimals],
      ],
      isLiveAvailable: [profile.isLiveAvailable],
    });
  }

  /** Translation key (+ params) for the first error of a touched control, or null. */
  getError(form: FormGroup, controlName: string): FormErrorMessage | null {
    return getTutorFieldError(form.get(controlName), controlName);
  }
}
