import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import type { ReservationStatus } from '../reservations/reservations-api.model';

// === ENUMS ===
// The API has no string enum converter: enums are numbers in the requests and in the responses.

/** Corresponds to: LessonStatus.cs */
export enum LessonStatus {
  Scheduled = 0,
  Held = 1,
  Missed = 2,
  Cancelled = 3,
}

/** Corresponds to: LessonMode.cs */
export enum LessonMode {
  Online = 0,
  InPerson = 1,
}

// === TIME FORMATS ===
// StartTime / EndTime are wall-clock strings WITHOUT a zone, for example "2026-11-25T14:00:00"
// (build them with formatWallClock in lesson-time.ts, never with toISOString()).
// Date filters (From, To, DateFrom, DateTo) are "yyyy-MM-dd" (formatDateOnly).
export type WallClockString = string;
export type DateOnlyString = string;

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Lessons (admin).
 * Corresponds to: ListLessonsQuery.cs
 */
export class ListLessonsRequest extends BasePagedQuery {
  /** "Contains" on subject name, tutor name or student name. */
  search?: string | null;
  tutorId?: number | null;
  studentId?: number | null;
  subjectId?: number | null;
  status?: LessonStatus | null;
  mode?: LessonMode | null;
  /** yyyy-MM-dd, inclusive. */
  dateFrom?: DateOnlyString | null;
  /** yyyy-MM-dd, inclusive. */
  dateTo?: DateOnlyString | null;
  /** 'StartTime', 'Subject', 'Tutor', 'Student', 'Status' or 'Mode' */
  sortBy: string = 'StartTime';
  /** 'asc' or 'desc' */
  sortDir: string = 'desc';
}

/**
 * Query parameters for GET /Lessons/me (the logged-in tutor or student; an admin gets 403).
 * Corresponds to: ListMyLessonsQuery.cs
 */
export class ListMyLessonsRequest extends BasePagedQuery {
  /** "Contains" on subject name, tutor name or student name. */
  search?: string | null;
  subjectId?: number | null;
  status?: LessonStatus | null;
  mode?: LessonMode | null;
  /** yyyy-MM-dd, inclusive. */
  from?: DateOnlyString | null;
  /** yyyy-MM-dd, inclusive. */
  to?: DateOnlyString | null;
  /** true = not ended yet, false = already ended, null = all. */
  upcoming?: boolean | null;
  /** 'StartTime', 'Subject', 'Tutor', 'Student', 'Status' or 'Mode' */
  sortBy: string = 'StartTime';
  /** 'asc' or 'desc' */
  sortDir: string = 'asc';
}

/**
 * Query parameters for GET /Lessons/tutor/{tutorId}/busy-slots. The tutor id is the route parameter.
 * From and To are required and at most 14 days apart.
 * Corresponds to: ListTutorBusySlotsQuery.cs
 */
export class ListTutorBusySlotsRequest extends BasePagedQuery {
  /** yyyy-MM-dd, inclusive. */
  from: DateOnlyString;
  /** yyyy-MM-dd, inclusive. */
  to: DateOnlyString;

  constructor(from: DateOnlyString, to: DateOnlyString) {
    super();
    this.from = from;
    this.to = to;
  }
}

/**
 * Row of GET /Lessons and GET /Lessons/me. Times are wall-clock strings without a zone.
 * Corresponds to: LessonListItemDto.cs
 */
export interface LessonListItemDto {
  id: number;
  tutorId: number;
  tutorName: string;
  studentId: number;
  studentName: string;
  subjectId: number;
  subjectName: string;
  startTime: WallClockString;
  endTime: WallClockString;
  status: LessonStatus;
  mode: LessonMode;
  /** Whole minutes between start and end (computed by the backend). */
  durationMinutes: number;
  /** The reservation of the lesson (null only for rows created before the Reservation step). */
  reservationId?: number | null;
  reservationStatus?: ReservationStatus | null;
}

export type ListLessonsResponse = PageResult<LessonListItemDto>;
export type ListMyLessonsResponse = PageResult<LessonListItemDto>;

/**
 * One booked time range of a tutor (no ids, no names).
 * Corresponds to: ListTutorBusySlotsQueryDto.cs
 */
export interface ListTutorBusySlotsQueryDto {
  startTime: WallClockString;
  endTime: WallClockString;
}

export type ListTutorBusySlotsResponse = PageResult<ListTutorBusySlotsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Body of POST /Lessons (student only). The student is the logged-in user; there is no student id.
 * Duration 30 to 240 minutes in 15-minute steps, start on a 15-minute boundary and in the future.
 * Corresponds to: CreateLessonCommand.cs
 */
export interface CreateLessonCommand {
  tutorId: number;
  subjectId: number;
  startTime: WallClockString;
  endTime: WallClockString;
  mode: LessonMode;
}

/**
 * Body of PUT /Lessons/{id}/status (tutor owner or admin). The id is in the route.
 * Only Held or Missed are accepted.
 * Corresponds to: UpdateLessonStatusCommand.cs
 */
export interface UpdateLessonStatusCommand {
  status: LessonStatus.Held | LessonStatus.Missed;
}
