import { AbstractControl, ValidationErrors } from '@angular/forms';
import { parseWallClock, sarajevoNow } from '../../api-services/lessons/lesson-time';

/**
 * Lesson booking limits and validator. Copied once from the backend
 * (LessonEntity.Constraints and CreateLessonCommandValidator):
 * start on a 15-minute boundary and in the future (Sarajevo time), no seconds,
 * end after start on the same day, duration 30 to 240 minutes in 15-minute steps.
 */
export const LESSON_LIMITS = {
  stepMinutes: 15,
  minDurationMinutes: 30,
  maxDurationMinutes: 240,
} as const;

/** Error key (as set by lessonTimes) -> translation key. */
export const LESSON_TIME_ERROR_KEYS: Readonly<Record<string, string>> = {
  timesRequired: 'LESSONS.VALIDATION.TIMES_REQUIRED',
  startStep: 'LESSONS.VALIDATION.START_STEP',
  startPast: 'LESSONS.VALIDATION.START_PAST',
  endSeconds: 'LESSONS.VALIDATION.END_SECONDS',
  endAfterStart: 'LESSONS.VALIDATION.END_AFTER_START',
  sameDay: 'LESSONS.VALIDATION.SAME_DAY',
  duration: 'LESSONS.VALIDATION.DURATION',
};

/**
 * Group validator for a form with the controls `startTime` and `endTime` (wall-clock strings,
 * for example "2026-11-25T14:00:00"). Several errors can be set at once.
 * "Now" is Sarajevo time, like the backend. The check runs when a value changes, so the form calls
 * `updateValueAndValidity()` again just before sending.
 */
export function lessonTimes(group: AbstractControl): ValidationErrors | null {
  const start = parseWallClock(group.get('startTime')?.value);
  const end = parseWallClock(group.get('endTime')?.value);

  if (!start || !end) {
    return { timesRequired: true };
  }

  const errors: ValidationErrors = {};

  if (start.getSeconds() !== 0 || start.getMinutes() % LESSON_LIMITS.stepMinutes !== 0) {
    errors['startStep'] = { step: LESSON_LIMITS.stepMinutes };
  }

  if (start.getTime() <= sarajevoNow().getTime()) {
    errors['startPast'] = true;
  }

  if (end.getSeconds() !== 0) {
    errors['endSeconds'] = true;
  }

  if (end.getTime() <= start.getTime()) {
    errors['endAfterStart'] = true;
  } else {
    if (
      end.getFullYear() !== start.getFullYear() ||
      end.getMonth() !== start.getMonth() ||
      end.getDate() !== start.getDate()
    ) {
      errors['sameDay'] = true;
    }

    const minutes = (end.getTime() - start.getTime()) / 60000;

    if (
      minutes < LESSON_LIMITS.minDurationMinutes ||
      minutes > LESSON_LIMITS.maxDurationMinutes ||
      minutes % LESSON_LIMITS.stepMinutes !== 0
    ) {
      errors['duration'] = {
        min: LESSON_LIMITS.minDurationMinutes,
        max: LESSON_LIMITS.maxDurationMinutes,
        step: LESSON_LIMITS.stepMinutes,
      };
    }
  }

  return Object.keys(errors).length ? errors : null;
}
