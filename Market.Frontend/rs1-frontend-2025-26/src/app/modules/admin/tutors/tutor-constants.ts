/**
 * Fixed lists for the tutor screens. Defined once so the list filter, the table and the edit dialog cannot disagree.
 */

/** Gender options (the backend field is a free string, max 20; these are the values the old registration form used). */
export interface TutorGenderOption {
  value: string;
  labelKey: string;
}

export const TUTOR_GENDERS: readonly TutorGenderOption[] = [
  { value: 'Muški', labelKey: 'TUTORS.GENDERS.MALE' },
  { value: 'Ženski', labelKey: 'TUTORS.GENDERS.FEMALE' },
];

/** Table column id -> backend SortBy value (ListTutorsQuery.SortFields). */
export const TUTOR_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  firstName: 'FirstName',
  lastName: 'LastName',
  city: 'City',
  hourlyRate: 'HourlyRate',
  yearsOfExperience: 'YearsOfExperience',
  rating: 'Rating',
};

/** Backend SortBy value -> table column id (reverse of TUTOR_SORT_BY_COLUMN). */
export const TUTOR_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(TUTOR_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);
