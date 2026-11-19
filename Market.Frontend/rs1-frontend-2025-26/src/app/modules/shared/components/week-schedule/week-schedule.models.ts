import { WallClockString } from '../../../../api-services/lessons/lessons-api.model';

/** Colour family of an event block (tokens --app-sched-online-* and --app-sched-inperson-*). */
export type ScheduleEventKind = 'online' | 'inPerson' | 'other';

/**
 * One block on the week grid (a lesson, for example).
 * start / end are wall-clock strings ("2026-11-25T14:00:00", as the API sends them) or local Dates.
 */
export interface ScheduleEvent {
  id: number | string;
  start: string | Date;
  end: string | Date;
  title: string;
  subtitle?: string | null;
  kind?: ScheduleEventKind;
  /** Drawn faded and struck through. */
  cancelled?: boolean;
}

/** A booked time range (the busy slots of a tutor). Greyed out and not selectable. */
export interface ScheduleRange {
  start: string | Date;
  end: string | Date;
}

/** Emitted when the user has clicked a start slot and an end slot. Wall-clock strings, no zone. */
export interface ScheduleSlotSelection {
  start: WallClockString;
  end: WallClockString;
}

// Grid configuration: Monday to Sunday, 08:00 to 21:00, 30-minute rows.
export const SCHEDULE_START_HOUR = 8;
export const SCHEDULE_END_HOUR = 21;
export const SCHEDULE_SLOT_MINUTES = 30;
