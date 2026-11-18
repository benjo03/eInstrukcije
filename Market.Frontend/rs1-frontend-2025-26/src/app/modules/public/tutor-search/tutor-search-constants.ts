import { difficultyLabelKey } from '../../tutor/tutor-subjects/tutor-subjects-constants';

/**
 * Fixed lists for the public tutor search.
 * SortBy values are SearchTutorsQuery.SortFields in the backend.
 */
export interface TutorSortOption {
  /** Value sent as SortBy. */
  value: string;
  labelKey: string;
}

export const TUTOR_SEARCH_SORT_OPTIONS: readonly TutorSortOption[] = [
  { value: 'Rating', labelKey: 'TUTOR_SEARCH.SORT.RATING' },
  { value: 'HourlyRate', labelKey: 'TUTOR_SEARCH.SORT.HOURLY_RATE' },
  { value: 'YearsOfExperience', labelKey: 'TUTOR_SEARCH.SORT.YEARS' },
  { value: 'Name', labelKey: 'TUTOR_SEARCH.SORT.NAME' },
];

/** Page size of the card list (the paginator bar offers 5, 10, 20 and 50). */
export const TUTOR_SEARCH_PAGE_SIZE = 10;

/**
 * Subject names that belong to more than one distinct subject of the same tutor
 * (for example "Matematika" at two difficulty levels). Their chips also show the level.
 */
export function duplicateSubjectNames(subjects: { id: number; name: string }[]): Set<string> {
  const idsByName = new Map<string, Set<number>>();
  for (const s of subjects) {
    const ids = idsByName.get(s.name) ?? new Set<number>();
    ids.add(s.id);
    idsByName.set(s.name, ids);
  }
  return new Set([...idsByName].filter(([, ids]) => ids.size > 1).map(([name]) => name));
}

/** Translation key of the level shown next to a duplicated subject name (shared difficulty level constants). */
export const subjectLevelKey = difficultyLabelKey;
