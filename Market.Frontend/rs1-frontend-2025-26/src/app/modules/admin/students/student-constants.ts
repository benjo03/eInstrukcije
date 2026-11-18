import { EducationLevel, PreferredLessonMode } from '../../../api-services/students/students-api.model';

/** Table column id -> backend SortBy value (ListStudentsQuery.SortFields). */
export const STUDENT_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  firstName: 'FirstName',
  lastName: 'LastName',
  email: 'Email',
  city: 'City',
  educationLevel: 'EducationLevel',
  grade: 'Grade',
};

/** Backend SortBy value -> table column id (reverse of STUDENT_SORT_BY_COLUMN). */
export const STUDENT_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(STUDENT_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);

export interface StudentEnumOption<T> {
  value: T;
  labelKey: string;
}

export const EDUCATION_LEVEL_OPTIONS: readonly StudentEnumOption<EducationLevel>[] = [
  { value: EducationLevel.ElementarySchool, labelKey: 'STUDENTS.EDUCATION_LEVELS.ELEMENTARY' },
  { value: EducationLevel.HighSchool, labelKey: 'STUDENTS.EDUCATION_LEVELS.HIGH_SCHOOL' },
];

export const PREFERRED_MODE_OPTIONS: readonly StudentEnumOption<PreferredLessonMode>[] = [
  { value: PreferredLessonMode.Online, labelKey: 'STUDENTS.PREFERRED_MODES.ONLINE' },
  { value: PreferredLessonMode.InPerson, labelKey: 'STUDENTS.PREFERRED_MODES.IN_PERSON' },
];

/** Translation key of an education level (0 and 1 are the only values the backend accepts). */
export function educationLevelKey(level: EducationLevel): string {
  return EDUCATION_LEVEL_OPTIONS.find((o) => o.value === level)?.labelKey ?? '';
}

/** Translation key of a preferred lesson mode. */
export function preferredModeKey(mode: PreferredLessonMode): string {
  return PREFERRED_MODE_OPTIONS.find((o) => o.value === mode)?.labelKey ?? '';
}
