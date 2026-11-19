import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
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
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import { ListSubjectsQueryDto, ListSubjectsRequest } from '../../../api-services/subjects/subjects-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { ScheduleEvent } from '../../shared/components/week-schedule/week-schedule.models';
import { BookLessonDialogComponent } from '../../shared/components/book-lesson-dialog/book-lesson-dialog.component';

const pad = (n: number): string => String(n).padStart(2, '0');

/**
 * "My lessons" of the student: a week calendar and a list of the same lessons (GET Lessons/me).
 * The list has backend paging, backend filters (live, debounced) and header sorting.
 * The week view always loads the whole week (From and To, page size 500) without the list filters.
 * A lesson can be cancelled from the list or by clicking its block, while it is Scheduled and has not started.
 */
@Component({
  selector: 'app-student-lessons',
  standalone: false,
  templateUrl: './student-lessons.component.html',
  styleUrl: './student-lessons.component.scss',
})
export class StudentLessonsComponent
  extends BaseListPagedComponent<LessonListItemDto, ListMyLessonsRequest>
  implements OnInit
{
  private api = inject(LessonsApiService);
  private subjectsApi = inject(SubjectsApiService);
  private dialog = inject(MatDialog);
  private router = inject(Router);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = ['startTime', 'subject', 'tutor', 'duration', 'mode', 'status', 'reservation', 'actions'];

  readonly statusOptions = LESSON_STATUS_OPTIONS;
  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly upcomingOptions = LESSON_UPCOMING_OPTIONS;
  readonly statusKey = lessonStatusKey;
  readonly modeKey = lessonModeKey;
  readonly LessonStatus = LessonStatus;

  subjects: ListSubjectsQueryDto[] = [];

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
              console.error('Load my lessons error:', err);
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
              console.error('Load week lessons error:', err);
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
          // The reservation status is part of the label (and of the tooltip), so the student sees Pending, Approved, ...
          subtitle: this.eventSubtitle(lesson),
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
    // Explicit request: the backend default page size is 10 and there are more subjects.
    this.subjectsApi.list(new ListSubjectsRequest()).subscribe({
      next: (response) => (this.subjects = response.items),
      error: (err) => console.error('Load subjects error:', err),
    });
  }

  // === Week ===

  private eventSubtitle(lesson: LessonListItemDto): string {
    if (lesson.reservationStatus === null || lesson.reservationStatus === undefined) {
      return lesson.tutorName;
    }

    return `${lesson.tutorName} · ${this.translate.instant(reservationStatusKey(lesson.reservationStatus))}`;
  }

  onWeekChange(monday: Date): void {
    this.weekStart = monday;
    this.reloadWeek$.next();
  }

  onEventClick(event: ScheduleEvent): void {
    const lesson = this.weekItems.find((l) => l.id === event.id);
    if (!lesson) {
      return;
    }

    if (this.canCancel(lesson)) {
      this.onCancel(lesson);
      return;
    }

    // Nothing to do with this lesson: show its details.
    this.dialogHelper
      .showInfo('LESSONS.DETAILS.TITLE', 'LESSONS.DETAILS.MESSAGE', {
        subject: lesson.subjectName,
        tutor: lesson.tutorName,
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

  onCancel(lesson: LessonListItemDto): void {
    this.dialogHelper
      .confirm('LESSONS.CANCEL.TITLE', 'LESSONS.CANCEL.MESSAGE', {
        subject: lesson.subjectName,
        tutor: lesson.tutorName,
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
      error: (err) => {
        this.stopLoading();
        console.error('Cancel lesson error:', err);
        // 403, 404 and 409 (already started, not scheduled) messages come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'LESSONS.CANCEL.ERROR')
          .subscribe();
        // The lesson may have changed meanwhile.
        this.reloadAll();
      },
    });
  }

  onBook(): void {
    this.dialog
      .open(BookLessonDialogComponent, {
        width: '1000px',
        maxWidth: '95vw',
        autoFocus: false,
        data: {},
      })
      .afterClosed()
      .subscribe((booked: boolean) => {
        if (booked) {
          this.dialogHelper.showBookingRequested().subscribe((toReservations) => {
            if (toReservations) void this.router.navigateByUrl('/student/reservations');
          });
          this.reloadAll();
        }
      });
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
