import { DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, ValidationErrors } from '@angular/forms';
import { EducationLevel } from '../../api-services/students/students-api.model';
import { FormErrorMessage, getTutorFieldError } from './tutor-validation';

/**
 * Student limits and validators (admin edit dialog now; registration and own profile later).
 * Copied once from the backend (StudentEntity.Constraints, StudentFieldsValidator, StudentGradeRules).
 * The name, email, gender and phone limits, the phone pattern and notBlank are the same for every user
 * (UserFieldRules in the backend) and are reused from tutor-validation.ts: TUTOR_LIMITS, TUTOR_PHONE_PATTERN, notBlank.
 * They were compared with UserFieldRules and MarketUserEntity.Constraints (names 100, email 200, gender 20, phone 30, same regex).
 */
export const STUDENT_LIMITS = {
  minAge: 6,
  maxAge: 100,
  minGrade: 1,
  maxElementaryGrade: 9,
  maxHighSchoolGrade: 4,
} as const;

/** Same as StudentGradeRules.MaxGradeFor: 9 for elementary school, 4 for high school. */
export function maxGradeFor(level: EducationLevel | null | undefined): number {
  return level === EducationLevel.HighSchool ? STUDENT_LIMITS.maxHighSchoolGrade : STUDENT_LIMITS.maxElementaryGrade;
}

/**
 * Grade validator for the edit form. It reads the sibling control `educationLevel`, so the form must call
 * `grade.updateValueAndValidity()` whenever the level changes (see StudentFormService).
 */
export function studentGrade(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  if (value === null || value === undefined || value === '') return null;

  const grade = Number(value);
  if (!Number.isInteger(grade)) return null; // reported by the `integer` validator

  const level = control.parent?.get('educationLevel')?.value as EducationLevel | null | undefined;
  const max = maxGradeFor(level);

  return grade < STUDENT_LIMITS.minGrade || grade > max ? { gradeRange: { min: STUDENT_LIMITS.minGrade, max } } : null;
}

/**
 * The allowed grades depend on the education level (9 or 4), so a level change re-validates the grade.
 * Call it once per form (it needs the controls `educationLevel` and `grade`, in the same group).
 * Used by the admin edit dialog, the registration and the own profile.
 */
export function revalidateGradeOnLevelChange(group: AbstractControl, destroyRef: DestroyRef): void {
  const level = group.get('educationLevel');
  const grade = group.get('grade');
  if (!level || !grade) return;

  level.valueChanges.pipe(takeUntilDestroyed(destroyRef)).subscribe(() => {
    grade.markAsTouched();
    grade.updateValueAndValidity();
  });
}

/** Translation key (+ params) for the first error of a touched control, or null. */
export function getStudentFieldError(control: AbstractControl | null, controlName: string): FormErrorMessage | null {
  if (control?.touched && control.errors?.['gradeRange']) {
    const range = control.errors['gradeRange'];
    return { key: 'STUDENTS.VALIDATION.GRADE_RANGE', params: { min: range.min, max: range.max } };
  }
  return getTutorFieldError(control, controlName);
}
