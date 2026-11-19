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
