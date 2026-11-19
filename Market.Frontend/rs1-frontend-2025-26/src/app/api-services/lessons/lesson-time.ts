/**
 * Wall-clock time helpers for the lesson API (D17).
 *
 * The backend stores and expects lesson times as wall-clock strings (Europe/Sarajevo) WITHOUT a zone,
 * for example "2026-11-25T14:00:00". A "Z" or an offset is rejected with 400.
 * So: never use toISOString(), toJSON() or anything else that converts to UTC. These helpers read and write
 * the local calendar fields of a Date only. Pure functions, no Angular imports.
 */

const pad = (n: number, length: number = 2): string => String(n).padStart(length, '0');

/** "yyyy-MM-dd" from the local fields of the date. Used for the From / To / DateFrom / DateTo filters. */
export function formatDateOnly(date: Date): string {
  return `${pad(date.getFullYear(), 4)}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

/** "yyyy-MM-ddTHH:mm:ss" from the local fields of the date. No zone, no "Z", no offset. */
export function formatWallClock(date: Date): string {
  return `${formatDateOnly(date)}T${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`;
}

const WALL_CLOCK = /^(\d{4})-(\d{2})-(\d{2})(?:[T ](\d{2}):(\d{2})(?::(\d{2}))?(?:\.\d+)?)?$/;

/**
 * Parses what the API sends ("2026-11-25T14:00:00", optionally with fractional seconds) or a "yyyy-MM-dd"
 * into a local Date with the same calendar fields. A string with a zone ("Z" or "+01:00") is not a wall-clock
 * string and gives null, so a zone can never shift a lesson silently.
 */
export function parseWallClock(value: string | null | undefined): Date | null {
  if (!value) {
    return null;
  }

  const match = WALL_CLOCK.exec(value.trim());

  if (!match) {
    return null;
  }

  const [, year, month, day, hour, minute, second] = match;
  const date = new Date(Number(year), Number(month) - 1, Number(day), Number(hour ?? 0), Number(minute ?? 0), Number(second ?? 0), 0);

  // Reject impossible dates such as 2026-02-31 (the Date constructor would roll them over).
  if (date.getFullYear() !== Number(year) || date.getMonth() !== Number(month) - 1 || date.getDate() !== Number(day)) {
    return null;
  }

  return date;
}

/** Same calendar day, midnight local time. */
export function startOfDay(date: Date): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate());
}

/** Calendar-day arithmetic. Works on the date fields, so it is safe across daylight saving changes. */
export function addDays(date: Date, days: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate() + days, date.getHours(), date.getMinutes(), date.getSeconds());
}

/** Adds minutes on the wall clock. */
export function addMinutes(date: Date, minutes: number): Date {
  return new Date(date.getFullYear(), date.getMonth(), date.getDate(), date.getHours(), date.getMinutes() + minutes, date.getSeconds());
}

/** The Monday (midnight) of the week that contains the date. */
export function startOfWeekMonday(date: Date): Date {
  const day = date.getDay(); // 0 = Sunday
  const offset = day === 0 ? -6 : 1 - day;

  return startOfDay(addDays(date, offset));
}

export function isSameDay(a: Date, b: Date): boolean {
  return a.getFullYear() === b.getFullYear() && a.getMonth() === b.getMonth() && a.getDate() === b.getDate();
}

const SARAJEVO_FORMAT = new Intl.DateTimeFormat('en-GB', {
  timeZone: 'Europe/Sarajevo',
  year: 'numeric',
  month: '2-digit',
  day: '2-digit',
  hour: '2-digit',
  minute: '2-digit',
  second: '2-digit',
  hourCycle: 'h23',
});

/**
 * "Now" on the Europe/Sarajevo wall clock, as a Date whose local fields are the Sarajevo fields.
 * Lesson times are Sarajevo wall-clock, so "is it in the past" must be answered on that clock and not on the
 * browser's own time zone (the backend does the same with SarajevoClock). Only use the result with the other
 * wall-clock helpers, never as a real instant.
 */
export function sarajevoNow(now: Date = new Date()): Date {
  const parts = SARAJEVO_FORMAT.formatToParts(now);
  const value = (type: string): number => Number(parts.find(p => p.type === type)?.value);

  return new Date(value('year'), value('month') - 1, value('day'), value('hour'), value('minute'), value('second'));
}
