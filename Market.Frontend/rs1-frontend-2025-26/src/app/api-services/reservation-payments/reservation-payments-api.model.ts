import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { DateOnlyString, WallClockString } from '../lessons/lessons-api.model';
import { ReservationStatus } from '../reservations/reservations-api.model';
import { ReservationPaymentStatus } from '../payments/payments-api.model';

// Enums are numbers in the requests and in the responses (the API has no string enum converter).
// ReservationPaymentStatus is defined once in payments-api.model.ts and is read-only here (D24).

// === QUERIES (READ) ===

/**
 * Query parameters for GET /ReservationPayments (admin).
 * Corresponds to: ListReservationPaymentsQuery.cs (+ PaymentListQueryBase.cs)
 */
export class ListReservationPaymentsRequest extends BasePagedQuery {
  /** "Contains" on the subject name and the student and tutor names (at most 100 characters). */
  search?: string | null;
  status?: ReservationPaymentStatus | null;
  studentId?: number | null;
  tutorId?: number | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateFrom?: DateOnlyString | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateTo?: DateOnlyString | null;
  minAmount?: number | null;
  maxAmount?: number | null;
  /** true = the tutor share was marked as paid out, false = it was not, null = all. */
  tutorExpensesPaid?: boolean | null;
  /** 'Amount', 'Status', 'PaidAt', 'LessonStart', 'Student', 'Tutor' or 'Created' */
  sortBy: string = 'LessonStart';
  /** 'asc' or 'desc' */
  sortDir: string = 'desc';
}

/** Row of GET /ReservationPayments and GET /ReservationPayments/{id}. Corresponds to: ReservationPaymentAdminDto.cs */
export interface ReservationPaymentAdminDto {
  id: number;
  reservationId: number;
  reservationStatus: ReservationStatus;

  tutorId: number;
  tutorName: string;
  studentId: number;
  studentName: string;
  subjectId: number;
  subjectName: string;

  lessonStart: WallClockString;
  lessonEnd: WallClockString;

  amount: number;
  systemFeeAmount: number;
  tutorExpensesAmount: number;
  tutorExpensesPaid: boolean;
  currency: string;

  status: ReservationPaymentStatus;
  stripePaymentIntentId?: string | null;
  paidAtUtc?: string | null;
  refundRequestedAtUtc?: string | null;
  refundedAtUtc?: string | null;
  refundedAmount: number;
  failureReason?: string | null;
  adminNote?: string | null;
  createdAtUtc: string;
}

export type ListReservationPaymentsResponse = PageResult<ReservationPaymentAdminDto>;

// === COMMANDS (WRITE) ===

/**
 * Body of POST /ReservationPayments. The amount is calculated by the server and the payment starts Pending,
 * so neither is sent. Corresponds to: CreateReservationPaymentCommand.cs
 */
export interface CreateReservationPaymentCommand {
  /** Must be greater than 0. */
  reservationId: number;
  /** At most 500 characters. */
  adminNote?: string | null;
}

/** Response of POST /ReservationPayments. Corresponds to: CreateReservationPaymentCommandDto.cs */
export interface CreateReservationPaymentCommandDto {
  id: number;
}

/**
 * Body of PUT /ReservationPayments/{id} (the id is in the route). Corresponds to: UpdateReservationPaymentCommand.cs
 * Only these two fields exist: the status is changed by the verified Stripe webhook only.
 */
export interface UpdateReservationPaymentCommand {
  /** At most 500 characters. */
  adminNote?: string | null;
  /** true is accepted only while the payment Status is Succeeded (409 otherwise). */
  tutorExpensesPaid: boolean;
}
