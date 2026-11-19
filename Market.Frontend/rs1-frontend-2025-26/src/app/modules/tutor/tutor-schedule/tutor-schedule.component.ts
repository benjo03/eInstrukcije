import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  LESSON_COLUMN_BY_SORT,
  LESSON_MODE_OPTIONS,
  LESSON_SORT_BY_COLUMN,
  LESSON_STATUS_OPTIONS,
  LESSON_UPCOMING_OPTIONS,
  lessonEventKind,
  lessonModeKey,
  lessonStatusKey,
} from '../../../core/constants/lesson-constants';
import { reservationStatusKey } from '../../../core/constants/reservation-constants';
import { LessonsApiService } from '../../../api-services/lessons/lessons-api.service';
import {
  LessonListItemDto,
  LessonMode,
  LessonStatus,
  ListMyLessonsRequest,
} from '../../../api-services/lessons/lessons-api.model';
import {
  addDays,
  formatDateOnly,
  parseWallClock,
  sarajevoNow,
  startOfWeekMonday,
} from '../../../api-services/lessons/lesson-time';
import { TutorSubjectsApiService } from '../../../api-services/tutor-subjects/tutor-subjects-api.service';
import { ListMyTutorSubjectsRequest } from '../../../api-services/tutor-subjects/tutor-subjects-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../../shared/models/dialog-config.model';
import { ScheduleEvent } from '../../shared/components/week-schedule/week-schedule.models';

const pad = (n: number): string => String(n).padStart(2, '0');

/**
 * Schedule of the tutor: a week calendar and a list of the same lessons (GET Lessons/me).
 * The list has backend paging, backend filters (live, debounced) and header sorting.
 * The week view always loads the whole week (From and To, page size 500) without the list filters.
 * The tutor can cancel a Scheduled lesson that has not started, and mark a Scheduled lesson that has
 * ended as Held or Missed (PUT Lessons/{id}/status). The backend checks every rule again.
 */
@Component({
  selector: 'app-tutor-schedule',
  standalone: false,
  templateUrl: './tutor-schedule.component.html',
  styleUrl: './tutor-schedule.component.scss',
})
export class TutorScheduleComponent
  extends BaseListPagedComponent<LessonListItemDto, ListMyLessonsRequest>
  implements OnInit
{
  private api = inject(LessonsApiService);
  private subjectsApi = inject(TutorSubjectsApiService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = ['startTime', 'subject', 'student', 'duration', 'mode', 'status', 'reservation', 'actions'];

  readonly statusOptions = LESSON_STATUS_OPTIONS;
  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly upcomingOptions = LESSON_UPCOMING_OPTIONS;
  readonly statusKey = lessonStatusKey;
  readonly modeKey = lessonModeKey;
  readonly LessonStatus = LessonStatus;
  readonly reservationStatusKey = reservationStatusKey;

  /** Only the subjects this tutor teaches, one option per subject. */
  subjects: { id: number; name: string }[] = [];
  subjectsLoaded = false;

  filterForm = this.fb.group({
    search: [''],
    status: [null as LessonStatus | null],
    mode: [null as LessonMode | null],
    subjectId: [null as number | null],
    upcoming: [null as boolean | null],
  });

  // === Week view ===
  weekStart: Date = startOfWeekMonday(sarajevoNow());
  weekItems: LessonListItemDto[] = [];
  weekEvents: ScheduleEvent[] = [];
  weekLoading = false;
  weekError: string | null = null;

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();
  private reloadWeek$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListMyLessonsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return LESSON_COLUMN_BY_SORT[this.request.sortBy] ?? 'startTime';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.listMy(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('LESSONS.MY.ERROR_LOAD'));
              console.error('Load tutor lessons error:', err);
              return EMPTY;
            })
          )
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((response) => {
        this.handlePageResult(response);
        this.stopLoading();
      });

    this.reloadWeek$
      .pipe(
        tap(() => {
          this.weekLoading = true;
          this.weekError = null;
        }),
        switchMap(() => {
          // The whole week with an explicit page size: the backend default is 10.
          const request = new ListMyLessonsRequest();
          request.from = formatDateOnly(this.weekStart);
          request.to = formatDateOnly(addDays(this.weekStart, 6));
          request.paging.pageSize = 500;

          return this.api.listMy(request).pipe(
            catchError((err) => {
              this.weekLoading = false;
              this.weekError = this.translate.instant('LESSONS.MY.ERROR_LOAD');
              console.error('Load tutor week error:', err);
              return EMPTY;
            })
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((response) => {
        this.weekItems = response.items;
        this.weekEvents = response.items.map((lesson) => ({
          id: lesson.id,
          start: lesson.startTime,
          end: lesson.endTime,
          title: lesson.subjectName,
          subtitle: lesson.studentName,
          kind: lessonEventKind(lesson.mode),
          cancelled: lesson.status === LessonStatus.Cancelled,
        }));
        this.weekLoading = false;
      });

    // Live filter: no search button, the list reloads while the user types or changes a control.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((value) => {
        this.request.search = value.search?.trim() || null;
        this.request.status = value.status ?? null;
        this.request.mode = value.mode ?? null;
        this.request.subjectId = value.subjectId ?? null;
        this.request.upcoming = value.upcoming ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadSubjects();
    this.initList();
    this.reloadWeek$.next();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private reloadAll(): void {
    this.loadPagedData();
    this.reloadWeek$.next();
  }

  private loadSubjects(): void {
    // GET TutorSubjects/me with an explicit request (the backend default page size is 10).
    // The rows are one per subject and category, so they are reduced to one option per subject.
    this.subjectsApi.listMy(new ListMyTutorSubjectsRequest()).subscribe({
      next: (response) => {
        const bySubject = new Map<number, string>();
        for (const row of response.items) {
          if (!bySubject.has(row.subjectId)) bySubject.set(row.subjectId, row.subjectName);
        }
        this.subjects = Array.from(bySubject, ([id, name]) => ({ id, name }));
        this.subjectsLoaded = true;
      },
      error: (err) => {
        console.error('Load tutor subjects error:', err);
        this.subjectsLoaded = true;
      },
    });
  }

  // === Week ===

  onWeekChange(monday: Date): void {
    this.weekStart = monday;
    this.reloadWeek$.next();
  }

  onEventClick(event: ScheduleEvent): void {
    const lesson = this.weekItems.find((l) => l.id === event.id);
    if (!lesson) {
      return;
    }

    if (this.canMark(lesson)) {
      this.chooseMark(lesson);
      return;
    }

    if (this.canCancel(lesson)) {
      this.onCancel(lesson);
      return;
    }

    // Nothing to do with this lesson: show its details.
    this.dialogHelper
      .showInfo('LESSONS.DETAILS.TITLE', 'LESSONS.DETAILS.TUTOR_MESSAGE', {
        subject: lesson.subjectName,
        student: lesson.studentName,
        date: this.dateText(lesson),
        mode: this.translate.instant(lessonModeKey(lesson.mode)),
        status: this.translate.instant(lessonStatusKey(lesson.status)),
      })
      .subscribe();
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = LESSON_SORT_BY_COLUMN[sort.active] ?? 'StartTime';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({ search: '', status: null, mode: null, subjectId: null, upcoming: null });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      (v.status ?? null) !== null ||
      (v.mode ?? null) !== null ||
      v.subjectId ||
      (v.upcoming ?? null) !== null
    );
  }

  // === Actions ===

  /** Only a Scheduled lesson that has not started (Sarajevo time). The backend checks it again. */
  canCancel(lesson: LessonListItemDto): boolean {
    const start = parseWallClock(lesson.startTime);
    return lesson.status === LessonStatus.Scheduled && !!start && start.getTime() > sarajevoNow().getTime();
  }

  /** Only a Scheduled lesson whose end time has passed (Sarajevo time). The backend checks it again. */
  canMark(lesson: LessonListItemDto): boolean {
    const end = parseWallClock(lesson.endTime);
    return lesson.status === LessonStatus.Scheduled && !!end && end.getTime() <= sarajevoNow().getTime();
  }

  onCancel(lesson: LessonListItemDto): void {
    this.dialogHelper
      .confirm('LESSONS.CANCEL.TITLE', 'LESSONS.CANCEL.TUTOR_MESSAGE', {
        subject: lesson.subjectName,
        student: lesson.studentName,
        date: this.dateText(lesson),
      })
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.performCancel(lesson);
        }
      });
  }

  private performCancel(lesson: LessonListItemDto): void {
    this.startLoading();

    this.api.cancel(lesson.id).subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'LESSONS.CANCEL.SUCCESS').subscribe();
        this.reloadAll();
      },
      error: (err) => this.handleActionError(err, 'LESSONS.CANCEL.ERROR', 'Cancel lesson error:'),
    });
  }

  /** Week block of a finished lesson: choose Held or Missed, then the confirmation of onMark. */
  private chooseMark(lesson: LessonListItemDto): void {
    this.dialogHelper
      .showCustom({
        type: DialogType.QUESTION,
        titleKey: 'LESSONS.STATUS_UPDATE.CHOOSE_TITLE',
        messageKey: 'LESSONS.STATUS_UPDATE.CHOOSE_MESSAGE',
        messageParams: {
          subject: lesson.subjectName,
          student: lesson.studentName,
          date: this.dateText(lesson),
        },
        buttons: [
          { type: DialogButton.CLOSE },
          { type: DialogButton.OK, translationKey: 'LESSONS.STATUS.MISSED', color: 'warn', result: LessonStatus.Missed },
          { type: DialogButton.SAVE, translationKey: 'LESSONS.STATUS.HELD', color: 'primary', result: LessonStatus.Held },
        ],
      })
      .subscribe((result) => {
        if (!result) {
          return;
        }
        if (result.button === DialogButton.SAVE) {
          this.onMark(lesson, LessonStatus.Held);
        } else if (result.button === DialogButton.OK) {
          this.onMark(lesson, LessonStatus.Missed);
        }
      });
  }

  onMark(lesson: LessonListItemDto, status: LessonStatus.Held | LessonStatus.Missed): void {
    this.dialogHelper
      .confirm('LESSONS.STATUS_UPDATE.TITLE', 'LESSONS.STATUS_UPDATE.MESSAGE', {
        subject: lesson.subjectName,
        student: lesson.studentName,
        date: this.dateText(lesson),
        status: this.translate.instant(lessonStatusKey(status)),
      })
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.performMark(lesson, status);
        }
      });
  }

  private performMark(lesson: LessonListItemDto, status: LessonStatus.Held | LessonStatus.Missed): void {
    this.startLoading();

    this.api.updateStatus(lesson.id, { status }).subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'LESSONS.STATUS_UPDATE.SUCCESS').subscribe();
        this.reloadAll();
      },
      error: (err) => this.handleActionError(err, 'LESSONS.STATUS_UPDATE.ERROR', 'Update lesson status error:'),
    });
  }

  private handleActionError(err: unknown, fallbackKey: string, logText: string): void {
    this.stopLoading();
    console.error(logText, err);
    // 403, 404 and 409 (not ended, not scheduled, already started) messages come from the backend.
    this.dialogHelper.showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? fallbackKey).subscribe();
    // The lesson may have changed meanwhile.
    this.reloadAll();
  }

  /** "dd.MM.yyyy HH:mm - HH:mm" of a lesson, for the dialogs. */
  private dateText(lesson: LessonListItemDto): string {
    const start = parseWallClock(lesson.startTime);
    const end = parseWallClock(lesson.endTime);
    if (!start || !end) {
      return '';
    }

    return `${pad(start.getDate())}.${pad(start.getMonth() + 1)}.${start.getFullYear()} ${pad(start.getHours())}:${pad(start.getMinutes())} - ${pad(end.getHours())}:${pad(end.getMinutes())}`;
  }
}
