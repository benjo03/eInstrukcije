import { Injectable, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import { GetSubjectByIdQueryDto } from '../../../../api-services/subjects/subjects-api.model';

/**
 * Limits copied from the backend (SubjectEntity.Constraints, CreateSubjectCommandValidator / UpdateSubjectCommandValidator).
 */
export const SUBJECT_LIMITS = {
  nameMaxLength: 100,
  descriptionMaxLength: 300,
  difficultyLevelMaxLength: 40,
} as const;

export interface FormErrorMessage {
  key: string;
  params?: Record<string, unknown>;
}

/** The backend uses NotEmpty, which also rejects whitespace-only text. */
function notBlank(control: AbstractControl): ValidationErrors | null {
  const value = control.value;
  return typeof value === 'string' && value.trim() === '' ? { required: true } : null;
}

/**
 * Pulls a readable message out of a backend error.
 * Backend errors are ErrorDto { code, message, traceId } (400 validation, 404, 409).
 */
export function extractApiErrorMessage(err: any): string | null {
  const error = err?.error;
  if (error) {
    if (typeof error === 'string') return error;
    if (error.message) return error.message;
    if (error.title) return error.title;
  }
  return null;
}

/**
 * Creates the create/edit form for subjects. Validators match the backend validators.
 */
@Injectable()
export class SubjectFormService {
  private fb = inject(FormBuilder);

  createSubjectForm(subject?: GetSubjectByIdQueryDto): FormGroup {
    return this.fb.group({
      name: [
        subject?.name ?? '',
        [Validators.required, notBlank, Validators.maxLength(SUBJECT_LIMITS.nameMaxLength)],
      ],
      description: [
        subject?.description ?? '',
        [Validators.maxLength(SUBJECT_LIMITS.descriptionMaxLength)],
      ],
      difficultyLevel: [
        subject?.difficultyLevel ?? null,
        [Validators.required, notBlank, Validators.maxLength(SUBJECT_LIMITS.difficultyLevelMaxLength)],
      ],
      categoryIds: [subject?.categories?.map(c => c.id) ?? [] as number[]],
    });
  }

  /** Translation key (+ params) for the first error of a touched control, or null. */
  getError(form: FormGroup, controlName: string): FormErrorMessage | null {
    const control = form.get(controlName);
    if (!control || !control.errors || !control.touched) {
      return null;
    }

    if (control.errors['required']) {
      return { key: 'VALIDATION.REQUIRED' };
    }
    if (control.errors['maxlength']) {
      return {
        key: 'VALIDATION.MAX_LENGTH',
        params: { max: control.errors['maxlength'].requiredLength },
      };
    }
    return { key: 'VALIDATION.CUSTOM' };
  }
}
