/**
 * Fixed lists for the admin tutors table.
 * (The gender options and the form limits are shared with the public screens: core/validators/tutor-validation.ts.)
 */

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
