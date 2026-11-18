import { SUBJECT_DIFFICULTY_LEVELS } from '../../admin/subjects/subject-difficulty-levels';

/**
 * Fixed lists for the "My subjects" screen.
 */

/** Table column id -> backend SortBy value (ListMyTutorSubjectsQuery.SortFields). */
export const TUTOR_SUBJECT_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  subjectName: 'SubjectName',
  difficultyLevel: 'DifficultyLevel',
  categoryName: 'CategoryName',
};

/** Backend SortBy value -> table column id (reverse of TUTOR_SUBJECT_SORT_BY_COLUMN). */
export const TUTOR_SUBJECT_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(TUTOR_SUBJECT_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);

/** Translation key of a difficulty level value; an unknown stored value is shown as it is. */
export function difficultyLabelKey(value: string): string {
  return SUBJECT_DIFFICULTY_LEVELS.find((l) => l.value === value)?.labelKey ?? value;
}
