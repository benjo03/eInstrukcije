import { AbstractControl, ValidationErrors } from '@angular/forms';

/**
 * Payment limits and filter validators. Copied once from the backend and shared by the student, tutor and admin lists:
 * PaymentListQueryValidator (Search 100, amounts not negative, DateTo not before DateFrom, MaxAmount not less than MinAmount)
 * and ReservationPaymentEntity.Constraints.AdminNoteMaxLength (500).
 */
export const PAYMENT_LIMITS = {
  searchMaxLength: 100,
  adminNoteMaxLength: 500,
} as const;

/** "Date from" after "Date to" is an error (backend: DateTo must not be before DateFrom). Values are yyyy-MM-dd. */
export function dateRange(group: AbstractControl): ValidationErrors | null {
  const from = group.get('dateFrom')?.value as string | null;
  const to = group.get('dateTo')?.value as string | null;

  return from && to && from > to ? { dateRange: true } : null;
}

/** MaxAmount less than MinAmount is an error (backend: MaxAmount must not be less than MinAmount). */
export function amountRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('minAmount')?.value as number | null;
  const max = group.get('maxAmount')?.value as number | null;

  return min !== null && max !== null && min !== undefined && max !== undefined && max < min
    ? { amountRange: true }
    : null;
}
