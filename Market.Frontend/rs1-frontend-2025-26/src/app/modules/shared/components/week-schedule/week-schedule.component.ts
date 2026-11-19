import { Component, DestroyRef, computed, inject, input, linkedSignal, output, signal } from '@angular/core';
import {
  addDays,
  addMinutes,
  formatWallClock,
  isSameDay,
  parseWallClock,
  sarajevoNow,
  startOfWeekMonday,
} from '../../../../api-services/lessons/lesson-time';
import {
  SCHEDULE_END_HOUR,
  SCHEDULE_SLOT_MINUTES,
  SCHEDULE_START_HOUR,
  ScheduleEvent,
  ScheduleRange,
  ScheduleSlotSelection,
} from './week-schedule.models';

interface SlotView {
  start: Date;
  end: Date;
  past: boolean;
  busy: boolean;
  selected: boolean;
  disabled: boolean;
  label: string;
}

interface EventView {
  event: ScheduleEvent;
  start: Date;
  end: Date;
  topPercent: number;
  heightPercent: number;
  leftPercent: number;
  widthPercent: number;
  timeLabel: string;
}

interface DayView {
  date: Date;
  /** Key under SCHEDULE.DAYS (MON to SUN). */
  dayKey: string;
  isToday: boolean;
  slots: SlotView[];
  events: EventView[];
}

interface Selection {
  start: Date;
  end: Date | null;
}

const DAY_KEYS = ['MON', 'TUE', 'WED', 'THU', 'FRI', 'SAT', 'SUN'];
const ROW_COUNT = ((SCHEDULE_END_HOUR - SCHEDULE_START_HOUR) * 60) / SCHEDULE_SLOT_MINUTES;
const TOTAL_MINUTES = (SCHEDULE_END_HOUR - SCHEDULE_START_HOUR) * 60;

const pad = (n: number): string => String(n).padStart(2, '0');

function toDate(value: string | Date | null | undefined): Date | null {
  if (!value) {
    return null;
  }

  return value instanceof Date ? value : parseWallClock(value);
}

/**
 * Week calendar (Monday to Sunday, 08:00 to 21:00, 30-minute rows), our own markup, no calendar package.
 *
 * - weekStart: any date inside the wanted week (default: this week). The grid always starts on Monday.
 * - events: blocks drawn at their times. busy: greyed-out ranges.
 * - selectable: click a free slot to set the start, click again to set the end (the end slot is included).
 *   Past slots and busy slots cannot be selected. Clicking the start slot twice makes a 30-minute selection.
 *   A click that would cross a busy slot, another day or go back starts a new selection.
 * - weekChange: the Monday of the new week (previous / next / today). The parent loads that week's data.
 * - eventClick: an event block was clicked. slotSelect: wall-clock start and end, no zone (D17).
 *
 * Day names come from the translation files (SCHEDULE.DAYS.*), so they follow the selected language.
 */
@Component({
  selector: 'app-week-schedule',
  standalone: false,
  templateUrl: './week-schedule.component.html',
  styleUrl: './week-schedule.component.scss',
})
export class WeekScheduleComponent {
  readonly weekStart = input<Date | string | null>(null);
  readonly events = input<ScheduleEvent[]>([]);
  readonly busy = input<ScheduleRange[]>([]);
  readonly selectable = input<boolean>(false);

  readonly weekChange = output<Date>();
  readonly eventClick = output<ScheduleEvent>();
  readonly slotSelect = output<ScheduleSlotSelection>();

  protected readonly rowCount = ROW_COUNT;

  private readonly now = signal(sarajevoNow());

  /** Monday of the shown week. Follows the weekStart input and changes with the navigation buttons. */
  protected readonly currentWeek = linkedSignal(() => startOfWeekMonday(toDate(this.weekStart()) ?? sarajevoNow()));

  /** Cleared whenever the week changes. */
  protected readonly selection = linkedSignal<Date, Selection | null>({
    source: this.currentWeek,
    computation: () => null,
  });

  /** One label per hour for the time column: a label on the full-hour rows only. */
  protected readonly timeRows: { label: string | null }[] = Array.from({ length: ROW_COUNT }, (_, i) => {
    const minutes = SCHEDULE_START_HOUR * 60 + i * SCHEDULE_SLOT_MINUTES;

    return { label: minutes % 60 === 0 ? `${pad(minutes / 60)}:00` : null };
  });

  protected readonly weekEnd = computed(() => addDays(this.currentWeek(), 6));

  private readonly busyRanges = computed(() =>
    this.busy()
      .map(range => ({ start: toDate(range.start), end: toDate(range.end) }))
      .filter((range): range is { start: Date; end: Date } => !!range.start && !!range.end)
  );

  protected readonly days = computed<DayView[]>(() => {
    const monday = this.currentWeek();
    const now = this.now();
    const busyRanges = this.busyRanges();
    const sel = this.selection();
    const selectable = this.selectable();
    const events = this.events();

    return DAY_KEYS.map((dayKey, index) => {
      const date = addDays(monday, index);
      const gridStart = new Date(date.getFullYear(), date.getMonth(), date.getDate(), SCHEDULE_START_HOUR, 0);
      const gridEnd = new Date(date.getFullYear(), date.getMonth(), date.getDate(), SCHEDULE_END_HOUR, 0);

      const slots: SlotView[] = Array.from({ length: ROW_COUNT }, (_, row) => {
        const start = addMinutes(gridStart, row * SCHEDULE_SLOT_MINUTES);
        const end = addMinutes(start, SCHEDULE_SLOT_MINUTES);
        const past = end.getTime() <= now.getTime();
        const busy = busyRanges.some(r => r.start.getTime() < end.getTime() && r.end.getTime() > start.getTime());
        const selected = !!sel && this.isInSelection(sel, start, end);

        return {
          start,
          end,
          past,
          busy,
          selected,
          disabled: !selectable || past || busy,
          label: `${pad(date.getDate())}.${pad(date.getMonth() + 1)}.${date.getFullYear()} ${pad(start.getHours())}:${pad(start.getMinutes())}`,
        };
      });

      return {
        date,
        dayKey,
        isToday: isSameDay(date, now),
        slots,
        events: this.layoutEvents(events, gridStart, gridEnd),
      };
    });
  });

  constructor() {
    const timer = setInterval(() => this.now.set(sarajevoNow()), 60_000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  protected previousWeek(): void {
    this.goToWeek(addDays(this.currentWeek(), -7));
  }

  protected nextWeek(): void {
    this.goToWeek(addDays(this.currentWeek(), 7));
  }

  protected today(): void {
    this.now.set(sarajevoNow());
    this.goToWeek(startOfWeekMonday(sarajevoNow()));
  }

  protected onSlotClick(slot: SlotView): void {
    if (slot.disabled) {
      return;
    }

    const sel = this.selection();

    // First click, or the previous selection is complete: start a new one.
    if (!sel || sel.end) {
      this.selection.set({ start: slot.start, end: null });
      return;
    }

    // Second click: the end slot must be on the same day, not before the start, and the range must be free.
    if (!isSameDay(sel.start, slot.start) || slot.start.getTime() < sel.start.getTime() || this.overlapsBusy(sel.start, slot.end)) {
      this.selection.set({ start: slot.start, end: null });
      return;
    }

    this.selection.set({ start: sel.start, end: slot.end });
    this.slotSelect.emit({ start: formatWallClock(sel.start), end: formatWallClock(slot.end) });
  }

  protected clearSelection(): void {
    this.selection.set(null);
  }

  protected onEventClick(view: EventView): void {
    this.eventClick.emit(view.event);
  }

  private goToWeek(monday: Date): void {
    this.currentWeek.set(monday);
    this.weekChange.emit(monday);
  }

  private isInSelection(sel: Selection, slotStart: Date, slotEnd: Date): boolean {
    if (!sel.end) {
      return slotStart.getTime() === sel.start.getTime();
    }

    return slotStart.getTime() >= sel.start.getTime() && slotEnd.getTime() <= sel.end.getTime();
  }

  private overlapsBusy(start: Date, end: Date): boolean {
    return this.busyRanges().some(r => r.start.getTime() < end.getTime() && r.end.getTime() > start.getTime());
  }

  /** Positions the events of one day in percent of the grid height, with simple side-by-side lanes for overlaps. */
  private layoutEvents(events: ScheduleEvent[], gridStart: Date, gridEnd: Date): EventView[] {
    const items = events
      .map(event => ({ event, start: toDate(event.start), end: toDate(event.end) }))
      .filter((item): item is { event: ScheduleEvent; start: Date; end: Date } => !!item.start && !!item.end)
      .filter(item => item.start.getTime() < gridEnd.getTime() && item.end.getTime() > gridStart.getTime())
      .sort((a, b) => a.start.getTime() - b.start.getTime() || a.end.getTime() - b.end.getTime());

    const laneEnds: number[] = [];
    const placed = items.map(item => {
      let lane = laneEnds.findIndex(end => end <= item.start.getTime());

      if (lane === -1) {
        lane = laneEnds.length;
        laneEnds.push(0);
      }

      laneEnds[lane] = item.end.getTime();

      return { ...item, lane };
    });

    const laneCount = Math.max(1, laneEnds.length);

    return placed.map(item => {
      const visibleStart = Math.max(item.start.getTime(), gridStart.getTime());
      const visibleEnd = Math.min(item.end.getTime(), gridEnd.getTime());
      const topMinutes = (visibleStart - gridStart.getTime()) / 60000;
      const heightMinutes = (visibleEnd - visibleStart) / 60000;

      return {
        event: item.event,
        start: item.start,
        end: item.end,
        topPercent: (topMinutes / TOTAL_MINUTES) * 100,
        heightPercent: (heightMinutes / TOTAL_MINUTES) * 100,
        leftPercent: (item.lane / laneCount) * 100,
        widthPercent: 100 / laneCount,
        timeLabel: `${pad(item.start.getHours())}:${pad(item.start.getMinutes())} - ${pad(item.end.getHours())}:${pad(item.end.getMinutes())}`,
      };
    });
  }
}
