/**
 * Difficulty levels offered for subjects. Defined once: the list filter and the create/edit dialog both use it,
 * so they cannot disagree. The values are the ones in the backend seed (the backend field is a free string, max 40).
 */
export interface SubjectDifficultyLevel {
  value: string;
  labelKey: string;
}

export const SUBJECT_DIFFICULTY_LEVELS: readonly SubjectDifficultyLevel[] = [
  { value: 'osnovna skola', labelKey: 'SUBJECTS.LEVELS.PRIMARY' },
  { value: 'srednja skola', labelKey: 'SUBJECTS.LEVELS.SECONDARY' },
];
