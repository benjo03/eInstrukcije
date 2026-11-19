import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { DateOnlyString, WallClockString } from '../lessons/lessons-api.model';
import { ReservationStatus } from '../reservations/reservations-api.model';

// === ENUMS ===
// The API has no string enum converter: enums are numbers in the requests and in the responses.

/** Corresponds to: ReservationPaymentStatus.cs. Only the verified Stripe webhook changes it, never the client. */
export enum ReservationPaymentStatus {
  Pending = 0,
  Succeeded = 1,
  Failed = 2,
  Refunded = 3,
  Cancelled = 4,
}

// === QUERIES (READ) ===

/** Response of GET /Payments/config. Corresponds to: GetPaymentConfigQueryDto.cs */
export interface GetPaymentConfigQueryDto {
  /** Stripe publishable key (served by the backend, never stored in the frontend). */
  publishableKey: string;
}

/** Response of POST /Payments/reservations/{id}/intent. Corresponds to: CreatePaymentIntentCommandDto.cs */
export interface CreatePaymentIntentCommandDto {
  paymentId: number;
  clientSecret: string;
  amount: number;
  /** Upper-case ISO code, for example EUR. */
  currency: string;
}

/** Response of GET /Payments/reservations/{id}. Corresponds to: GetPaymentStatusQueryDto.cs */
export interface GetPaymentStatusQueryDto {
  paymentId: number;
  reservationId: number;
  reservationStatus: ReservationStatus;
  paymentStatus: ReservationPaymentStatus;
  amount: number;
  currency: string;
  paidAtUtc?: string | null;
  failureReason?: string | null;
}

/**
 * Query parameters for GET /Payments/me and GET /Payments/earnings (the person comes from the token).
 * Corresponds to: PaymentListQueryBase.cs
 */
export class ListMyPaymentsRequest extends BasePagedQuery {
  /** "Contains" on the subject name and the student and tutor names. */
  search?: string | null;
  status?: ReservationPaymentStatus | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateFrom?: DateOnlyString | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateTo?: DateOnlyString | null;
  minAmount?: number | null;
  maxAmount?: number | null;
  /** 'Amount', 'Status', 'PaidAt', 'LessonStart', 'Student', 'Tutor' or 'Created' */
  sortBy: string = 'LessonStart';
  /** 'asc' or 'desc' */
  sortDir: string = 'desc';
}

/** Same parameters for the tutor's earnings list. */
export class ListMyEarningsRequest extends ListMyPaymentsRequest {}

/** Row of GET /Payments/me and GET /Payments/earnings. Corresponds to: PaymentListItemDto.cs */
export interface PaymentListItemDto {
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
  paidAtUtc?: string | null;
  refundRequestedAtUtc?: string | null;
  refundedAtUtc?: string | null;
  refundedAmount: number;
  failureReason?: string | null;
  createdAtUtc: string;
}

export type ListMyPaymentsResponse = PageResult<PaymentListItemDto>;

/** Response of GET /Payments/earnings/summary. Corresponds to: GetEarningsSummaryQueryDto.cs */
export interface GetEarningsSummaryQueryDto {
  earnedAmount: number;
  paidOutAmount: number;
  pendingAmount: number;
  refundedAmount: number;
  succeededCount: number;
  pendingCount: number;
}
