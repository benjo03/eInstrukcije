import { ReservationPaymentStatus } from '../../api-services/payments/payments-api.model';
import { LessonEnumOption } from './lesson-constants';

export const PAYMENT_STATUS_OPTIONS: readonly LessonEnumOption<ReservationPaymentStatus>[] = [
  { value: ReservationPaymentStatus.Pending, labelKey: 'PAYMENTS.STATUS.PENDING' },
  { value: ReservationPaymentStatus.Succeeded, labelKey: 'PAYMENTS.STATUS.SUCCEEDED' },
  { value: ReservationPaymentStatus.Failed, labelKey: 'PAYMENTS.STATUS.FAILED' },
  { value: ReservationPaymentStatus.Refunded, labelKey: 'PAYMENTS.STATUS.REFUNDED' },
  { value: ReservationPaymentStatus.Cancelled, labelKey: 'PAYMENTS.STATUS.CANCELLED' },
];

export function paymentStatusKey(status: ReservationPaymentStatus | null | undefined): string {
  return PAYMENT_STATUS_OPTIONS.find((o) => o.value === status)?.labelKey ?? '';
}

/** All payments are charged in euro (the backend returns the code per row as well). */
export const PAYMENT_CURRENCY = 'EUR';

/**
 * Table column id -> backend SortBy value (PaymentListHelper.SortFields: Amount, Status, PaidAt, LessonStart,
 * Student, Tutor, Created). Subject and refunded amount are not sortable; "Created" has a column only on the admin screen.
 */
export const PAYMENT_SORT_BY_COLUMN: Readonly<Record<string, string>> = {
  tutor: 'Tutor',
  student: 'Student',
  lessonStart: 'LessonStart',
  amount: 'Amount',
  status: 'Status',
  paidAt: 'PaidAt',
  created: 'Created',
};

/** Backend SortBy value -> table column id (reverse of PAYMENT_SORT_BY_COLUMN). */
export const PAYMENT_COLUMN_BY_SORT: Readonly<Record<string, string>> = Object.fromEntries(
  Object.entries(PAYMENT_SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);
