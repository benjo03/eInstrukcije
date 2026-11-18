import { DestroyRef, Injectable, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { GetMyStudentProfileQueryDto } from '../../../../api-services/students/students-api.model';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import {
  FormErrorMessage,
  integer,
  notBlank,
  TUTOR_LIMITS,
  TUTOR_PHONE_PATTERN,
  TUTOR_USERNAME_PATTERN,
} from '../../../../core/validators/tutor-validation';
import {
  getStudentFieldError,
  revalidateGradeOnLevelChange,
  STUDENT_LIMITS,
  studentGrade,
} from '../../../../core/validators/student-validation';
import { usernameAvailableValidator } from '../../../../core/validators/username-available.validator';

/**
 * Creates the own-profile form. The validators match UpdateMyStudentProfileCommandValidator
 * (StudentFieldsValidator + username rules; there is no password in this command).
 */
@Injectable()
export class StudentProfileFormService {
  private fb = inject(FormBuilder);
  private usersApi = inject(UsersApiService);
  private destroyRef = inject(DestroyRef);

  /** The username that is saved right now. It is always "free" for its owner (checklist #13). */
  ownUsername = '';

  createForm(profile: GetMyStudentProfileQueryDto): FormGroup {
    const L = TUTOR_LIMITS;
    const S = STUDENT_LIMITS;
    this.ownUsername = profile.username;

    const form = this.fb.group({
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
          // The student's own current username is not reported as taken.
          asyncValidators: [usernameAvailableValidator(this.usersApi, () => this.ownUsername)],
        },
      ],
      email: [
        profile.email,
        [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)],
      ],
      gender: [profile.gender ?? null, [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
      age: [profile.age ?? null, [Validators.required, integer, Validators.min(S.minAge), Validators.max(S.maxAge)]],
      phoneNumber: [
        profile.phoneNumber ?? '',
        [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
      ],
      cityId: [profile.cityId ?? null, [Validators.required, Validators.min(1)]],
      educationLevel: [profile.educationLevel, [Validators.required]],
      grade: [profile.grade, [Validators.required, integer, studentGrade]],
      preferredMode: [profile.preferredMode, [Validators.required]],
    });

    revalidateGradeOnLevelChange(form, this.destroyRef);

    return form;
  }

  /** Translation key (+ params) for the first error of a touched control, or null. */
  getError(form: FormGroup, controlName: string): FormErrorMessage | null {
    return getStudentFieldError(form.get(controlName), controlName);
  }
}
