import { DestroyRef, Injectable, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ListStudentsQueryDto } from '../../../../api-services/students/students-api.model';
import {
  FormErrorMessage,
  integer,
  notBlank,
  TUTOR_LIMITS,
  TUTOR_PHONE_PATTERN,
} from '../../../../core/validators/tutor-validation';
import { getStudentFieldError, STUDENT_LIMITS, studentGrade } from '../../../../core/validators/student-validation';

/**
 * Creates the edit form for students (admin). Validators match StudentFieldsValidator and StudentGradeRules in the backend.
 * Username and password are not part of the admin update (UpdateStudentCommand has neither).
 */
@Injectable()
export class StudentFormService {
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  createStudentForm(student: ListStudentsQueryDto): FormGroup {
    const L = TUTOR_LIMITS;
    const S = STUDENT_LIMITS;

    const form = this.fb.group({
      firstName: [student.firstName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      lastName: [student.lastName, [Validators.required, notBlank, Validators.maxLength(L.nameMaxLength)]],
      email: [
        student.email,
        [Validators.required, notBlank, Validators.email, Validators.maxLength(L.emailMaxLength)],
      ],
      gender: [student.gender ?? null, [Validators.required, notBlank, Validators.maxLength(L.genderMaxLength)]],
      age: [student.age ?? null, [Validators.required, integer, Validators.min(S.minAge), Validators.max(S.maxAge)]],
      phoneNumber: [
        student.phoneNumber ?? '',
        [Validators.required, notBlank, Validators.maxLength(L.phoneMaxLength), Validators.pattern(TUTOR_PHONE_PATTERN)],
      ],
      cityId: [student.cityId ?? null, [Validators.required, Validators.min(1)]],
      educationLevel: [student.educationLevel, [Validators.required]],
      grade: [student.grade, [Validators.required, integer, studentGrade]],
      preferredMode: [student.preferredMode, [Validators.required]],
    });

    // The allowed grades depend on the level (9 or 4), so a level change re-validates the grade.
    form
      .get('educationLevel')!
      .valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        const grade = form.get('grade')!;
        grade.markAsTouched();
        grade.updateValueAndValidity();
      });

    return form;
  }

  /** Translation key (+ params) for the first error of a touched control, or null. */
  getError(form: FormGroup, controlName: string): FormErrorMessage | null {
    return getStudentFieldError(form.get(controlName), controlName);
  }
}
