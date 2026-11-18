import { DestroyRef, Injectable, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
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

/** confirmPassword must equal password (frontend only; the register command has no confirm field). */
function confirmPasswordMatches(control: AbstractControl): ValidationErrors | null {
  const password = control.parent?.get('password')?.value;
  const confirm = control.value;
  if (!confirm) return null; // an empty value is reported by Validators.required
  return confirm === password ? null : { passwordMismatch: true };
}

/**
 * Creates the 3-step registration form. The validators match RegisterStudentCommandValidator
 * (StudentFieldsValidator + username + password). The name, email, gender, phone, username and password rules are the
 * same for every user (UserFieldRules) and come from tutor-validation.ts; age and grade come from student-validation.ts.
 *
 * Step 1 `personal`, step 2 `school`, step 3 `account`.
 * There is no photo (D26) and no role: the backend sets the role itself.
 */
@Injectable()
export class StudentRegistrationFormService {
  private fb = inject(FormBuilder);
  private usersApi = inject(UsersApiService);
  private destroyRef = inject(DestroyRef);

  createForm(): FormGroup {
    const L = TUTOR_LIMITS;
    const S = STUDENT_LIMITS;

    const form = this.fb.group({
      personal: this.fb.group({
        firstName: ['', [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
        lastName: ['', [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
        gender: ['', [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
        cityId: [null as number | null, [Validators.required, Validators.min(1)]],
        age: [null as number | null, [Validators.required, integer, Validators.min(S.minAge), Validators.max(S.maxAge)]],
        email: ['', [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)]],
        phoneNumber: [
          '',
          [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
        ],
      }),
      school: this.fb.group({
        educationLevel: [null as number | null, [Validators.required]],
        grade: [null as number | null, [Validators.required, integer, studentGrade]],
        preferredMode: [null as number | null, [Validators.required]],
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

    // The allowed grades depend on the level (9 or 4), so a level change re-validates the grade.
    revalidateGradeOnLevelChange(form.get('school')!, this.destroyRef);

    return form;
  }

  /** Translation key (+ params) for the first error of a touched control, or null. `path` is e.g. 'personal.email'. */
  getError(form: FormGroup, path: string): FormErrorMessage | null {
    const name = path.split('.').pop() ?? path;
    return getStudentFieldError(form.get(path), name);
  }
}
