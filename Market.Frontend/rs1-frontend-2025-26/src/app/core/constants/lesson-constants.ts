import { LessonMode, LessonStatus } from '../../api-services/lessons/lessons-api.model';
import { ScheduleEventKind } from '../../modules/shared/components/week-schedule/week-schedule.models';

export interface LessonEnumOption<T> {
  value: T;
  labelKey: string;
}

export const LESSON_STATUS_OPTIONS: readonly LessonEnumOption<LessonStatus>[] = [
  { value: LessonStatus.Scheduled, labelKey: 'LESSONS.STATUS.SCHEDULED' },
  { value: LessonStatus.Held, labelKey: 'LESSONS.STATUS.HELD' },
  { value: LessonStatus.Missed, labelKey: 'LESSONS.STATUS.MISSED' },
  { value: LessonStatus.Cancelled, labelKey: 'LESSONS.STATUS.CANCELLED' },
];

export const LESSON_MODE_OPTIONS: readonly LessonEnumOption<LessonMode>[] = [
  { value: LessonMode.Online, labelKey: 'LESSONS.MODE.ONLINE' },
  { value: LessonMode.InPerson, labelKey: 'LESSONS.MODE.IN_PERSON' },
];

/** Upcoming filter of the list: all lessons, not ended yet (true) or already ended (false). */
export const LESSON_UPCOMING_OPTIONS: readonly LessonEnumOption<boolean | null>[] = [
  { value: null, labelKey: 'LESSONS.FILTERS.TIME_ALL' },
  { value: true, labelKey: 'LESSONS.FILTERS.TIME_UPCOMING' },
  { value: false, labelKey: 'LESSONS.FILTERS.TIME_PAST' },
];

export function lessonStatusKey(status: LessonStatus): string {
  return LESSON_STATUS_OPTIONS.find((o) => o.value === status)?.labelKey ?? '';
}

export function lessonModeKey(mode: LessonMode): string {
  return LESSON_MODE_OPTIONS.find((o) => o.value === mode)?.labelKey ?? '';
}

/** Colour family of a lesson block on the week grid. */
export function lessonEventKind(mode: LessonMode): ScheduleEventKind {
  return mode === LessonMode.InPerson ? 'inPerson' : 'online';
}

/**
 * Table column id -> backend SortBy value (ListMyLessonsQuery.SortFields:
 * StartTime, Subject, Tutor, Student, Status, Mode). Duration and the actions are not sortable.
 * The student side has no student column (every lesson is the student's own).
 */
export const LESSON_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  startTime: 'StartTime',
  subject: 'Subject',
  tutor: 'Tutor',
  student: 'Student',
  status: 'Status',
  mode: 'Mode',
};

/** Backend SortBy value -> table column id (reverse of LESSON_SORT_BY_COLUMN). */
export const LESSON_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(LESSON_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);
