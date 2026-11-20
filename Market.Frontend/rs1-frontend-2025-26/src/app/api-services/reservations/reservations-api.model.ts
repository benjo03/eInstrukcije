import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { DateOnlyString, LessonMode, LessonStatus, WallClockString } from '../lessons/lessons-api.model';
import type { ReservationPaymentStatus } from '../payments/payments-api.model';

// === ENUMS ===
// The API has no string enum converter: enums are numbers in the requests and in the responses.

/** Corresponds to: ReservationStatus.cs */
export enum ReservationStatus {
  Pending = 0,
  Approved = 1,
  Paid = 2,
  Rejected = 3,
  Cancelled = 4,
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Reservations/me (the logged-in tutor or student; an admin gets 403).
 * The role comes from the token, there is no id in the request.
 * Corresponds to: ListMyReservationsQuery.cs
 */
export class ListMyReservationsRequest extends BasePagedQuery {
  /** "Contains" on the other side's name (student for a tutor, tutor for a student) or the subject name. */
  search?: string | null;
  status?: ReservationStatus | null;
  subjectId?: number | null;
  mode?: LessonMode | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateFrom?: DateOnlyString | null;
  /** Lesson start day, yyyy-MM-dd, inclusive. */
  dateTo?: DateOnlyString | null;
  /** true = lesson not ended yet, false = already ended (Europe/Sarajevo), null = all. */
  upcoming?: boolean | null;
  /** 'Status', 'LessonStart', 'Counterpart', 'Subject', 'Mode' or 'Requested' */
  sortBy: string = 'Status';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Row of GET /Reservations/me. Lesson times are wall-clock strings without a zone, timestamps are UTC.
 * Corresponds to: ReservationListItemDto.cs
 */
export interface ReservationListItemDto {
  id: number;
  lessonId: number;
  status: ReservationStatus;

  createdAtUtc: string;
  approvedAtUtc?: string | null;
  rejectedAtUtc?: string | null;
  cancelledAtUtc?: string | null;

  tutorId: number;
  tutorName: string;
  /** The tutor's USER id (not the tutor id): the chat identifies people by user id. */
  tutorUserId: number;
  /** The tutor's free-text availability (D28). */
  tutorAvailability: string;

  studentId: number;
  studentName: string;
  /** The student's USER id (not the student id): the chat identifies people by user id. */
  studentUserId: number;

  subjectId: number;
  subjectName: string;

  startTime: WallClockString;
  endTime: WallClockString;
  mode: LessonMode;
  lessonStatus: LessonStatus;

  /** Pending and the lesson has already started (Europe/Sarajevo). Computed by the backend per request. */
  isExpired: boolean;

  /** Whole minutes between start and end (computed by the backend). */
  durationMinutes: number;
  /** Price of the lesson (hourly rate x minutes / 60), calculated by the backend. */
  amount: number;

  /** Status of the reservation's payment; null when it has none (Pending, Rejected, ...). Set only by the Stripe webhook. */
  paymentStatus?: ReservationPaymentStatus | null;
}

export type ListMyReservationsResponse = PageResult<ReservationListItemDto>;
