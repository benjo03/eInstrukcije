import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { Observable, catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  LESSON_MODE_OPTIONS,
  LESSON_UPCOMING_OPTIONS,
  lessonModeKey,
} from '../../../core/constants/lesson-constants';
import {
  RESERVATION_COLUMN_BY_SORT,
  RESERVATION_SORT_BY_COLUMN,
  RESERVATION_STATUS_OPTIONS,
  reservationAllowsChat,
  reservationStatusKey,
} from '../../../core/constants/reservation-constants';
import { LessonMode } from '../../../api-services/lessons/lessons-api.model';
import { parseWallClock } from '../../../api-services/lessons/lesson-time';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import {
  ListMyReservationsRequest,
  ReservationListItemDto,
  ReservationStatus,
} from '../../../api-services/reservations/reservations-api.model';
import { TutorSubjectsApiService } from '../../../api-services/tutor-subjects/tutor-subjects-api.service';
import { ListMyTutorSubjectsRequest } from '../../../api-services/tutor-subjects/tutor-subjects-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

const pad = (n: number): string => String(n).padStart(2, '0');

/** "Date from" after "Date to" is an error (the backend answers 400 for it). Values are yyyy-MM-dd, so strings compare. */
function dateRange(group: AbstractControl): ValidationErrors | null {
  const from = group.get('dateFrom')?.value as string | null;
  const to = group.get('dateTo')?.value as string | null;

  return from && to && from > to ? { dateRange: true } : null;
}

/**
 * Reservation requests of the tutor (GET Reservations/me): backend paging, backend filters (live, debounced)
 * and header sorting. The tutor approves or rejects a Pending request that has not expired; the backend
 * checks every rule again (ownership, status, expiry) and its error text is shown.
 */
@Component({
  selector: 'app-tutor-reservations',
  standalone: false,
  templateUrl: './tutor-reservations.component.html',
  styleUrl: './tutor-reservations.component.scss',
})
export class TutorReservationsComponent
  extends BaseListPagedComponent<ReservationListItemDto, ListMyReservationsRequest>
  implements OnInit
{
  private api = inject(ReservationsApiService);
  private subjectsApi = inject(TutorSubjectsApiService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = [
    'startTime',
    'student',
    'subject',
    'duration',
    'mode',
    'amount',
    'requested',
    'status',
    'actions',
  ];

  readonly statusOptions = RESERVATION_STATUS_OPTIONS;
  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly upcomingOptions = LESSON_UPCOMING_OPTIONS;
  readonly statusKey = reservationStatusKey;
  readonly canMessage = reservationAllowsChat;
  readonly modeKey = lessonModeKey;

  /** Only the subjects this tutor teaches, one option per subject. */
  subjects: { id: number; name: string }[] = [];
  subjectsLoaded = false;

  filterForm = this.fb.group(
    {
      search: [''],
      status: [null as ReservationStatus | null],
      subjectId: [null as number | null],
      mode: [null as LessonMode | null],
      upcoming: [null as boolean | null],
      dateFrom: [''],
      dateTo: [''],
    },
    { validators: dateRange }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListMyReservationsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return RESERVATION_COLUMN_BY_SORT[this.request.sortBy] ?? 'status';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.listMy(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('RESERVATIONS.TUTOR.ERROR_LOAD'));
              console.error('Load tutor reservations error:', err);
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

    // Live filter: no search button, the list reloads while the user types or changes a control.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((value) => {
        // A range with "from" after "to" is shown in the form and not sent.
        if (this.filterForm.invalid) return;

        this.request.search = value.search?.trim() || null;
        this.request.status = value.status ?? null;
        this.request.subjectId = value.subjectId ?? null;
        this.request.mode = value.mode ?? null;
        this.request.upcoming = value.upcoming ?? null;
        this.request.dateFrom = value.dateFrom || null;
        this.request.dateTo = value.dateTo || null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadSubjects();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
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

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = RESERVATION_SORT_BY_COLUMN[sort.active] ?? 'Status';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      status: null,
      subjectId: null,
      mode: null,
      upcoming: null,
      dateFrom: '',
      dateTo: '',
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      (v.status ?? null) !== null ||
      v.subjectId ||
      (v.mode ?? null) !== null ||
      (v.upcoming ?? null) !== null ||
      v.dateFrom ||
      v.dateTo
    );
  }

  // === Actions ===

  /** Approve and reject are offered only for a Pending request that has not expired. The backend checks it again. */
  canDecide(row: ReservationListItemDto): boolean {
    return row.status === ReservationStatus.Pending && !row.isExpired;
  }

  onApprove(row: ReservationListItemDto): void {
    this.dialogHelper
      .confirm('RESERVATIONS.APPROVE.TITLE', 'RESERVATIONS.APPROVE.MESSAGE', this.dialogParams(row))
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.perform(this.api.approve(row.id), 'RESERVATIONS.APPROVE', 'Approve reservation error:');
        }
      });
  }

  onReject(row: ReservationListItemDto): void {
    this.dialogHelper
      .confirm('RESERVATIONS.REJECT.TITLE', 'RESERVATIONS.REJECT.MESSAGE', this.dialogParams(row))
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.perform(this.api.reject(row.id), 'RESERVATIONS.REJECT', 'Reject reservation error:');
        }
      });
  }

  private perform(call: Observable<void>, textKey: string, logText: string): void {
    this.startLoading();

    call.subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', `${textKey}.SUCCESS`).subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error(logText, err);
        // 403, 404 and 409 (not pending, expired, lesson not scheduled) texts come from the backend.
        this.dialogHelper.showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? `${textKey}.ERROR`).subscribe();
        // The request may have changed meanwhile (for example the student cancelled it).
        this.loadPagedData();
      },
    });
  }

  private dialogParams(row: ReservationListItemDto): Record<string, string> {
    return { subject: row.subjectName, student: row.studentName, date: this.dateText(row) };
  }

  /** "dd.MM.yyyy HH:mm - HH:mm" of the lesson, for the dialogs. */
  private dateText(row: ReservationListItemDto): string {
    const start = parseWallClock(row.startTime);
    const end = parseWallClock(row.endTime);
    if (!start || !end) {
      return '';
    }

    return `${pad(start.getDate())}.${pad(start.getMonth() + 1)}.${start.getFullYear()} ${pad(start.getHours())}:${pad(start.getMinutes())} - ${pad(end.getHours())}:${pad(end.getMinutes())}`;
  }
}
