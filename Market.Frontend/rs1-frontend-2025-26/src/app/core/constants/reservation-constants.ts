import { ReservationStatus } from '../../api-services/reservations/reservations-api.model';
import { LessonEnumOption } from './lesson-constants';

export const RESERVATION_STATUS_OPTIONS: readonly LessonEnumOption<ReservationStatus>[] = [
  { value: ReservationStatus.Pending, labelKey: 'RESERVATIONS.STATUS.PENDING' },
  { value: ReservationStatus.Approved, labelKey: 'RESERVATIONS.STATUS.APPROVED' },
  { value: ReservationStatus.Paid, labelKey: 'RESERVATIONS.STATUS.PAID' },
  { value: ReservationStatus.Rejected, labelKey: 'RESERVATIONS.STATUS.REJECTED' },
  { value: ReservationStatus.Cancelled, labelKey: 'RESERVATIONS.STATUS.CANCELLED' },
];

/** The chat is open while the reservation is Pending, Approved or Paid (the backend rule of POST Messages). */
export function reservationAllowsChat(status: ReservationStatus | null | undefined): boolean {
  return status === ReservationStatus.Pending || status === ReservationStatus.Approved || status === ReservationStatus.Paid;
}

export function reservationStatusKey(status: ReservationStatus | null | undefined): string {
  return RESERVATION_STATUS_OPTIONS.find((o) => o.value === status)?.labelKey ?? '';
}

/**
 * Table column id -> backend SortBy value (ListMyReservationsQuery:
 * Status, LessonStart, Counterpart, Subject, Mode, Requested). Duration, amount and actions are not sortable.
 */
export const RESERVATION_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  status: 'Status',
  startTime: 'LessonStart',
  student: 'Counterpart',
  subject: 'Subject',
  mode: 'Mode',
  requested: 'Requested',
};

/** Backend SortBy value -> table column id (reverse of RESERVATION_SORT_BY_COLUMN). */
export const RESERVATION_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(RESERVATION_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);
