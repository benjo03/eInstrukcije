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
