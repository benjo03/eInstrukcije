import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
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
} from '../../../core/constants/reservation-constants';
import { LessonMode, LessonStatus } from '../../../api-services/lessons/lessons-api.model';
import { ReservationPaymentStatus } from '../../../api-services/payments/payments-api.model';
import { LessonsApiService } from '../../../api-services/lessons/lessons-api.service';
import { parseWallClock, sarajevoNow } from '../../../api-services/lessons/lesson-time';
import {
  ListMyReservationsRequest,
  ReservationListItemDto,
  ReservationStatus,
} from '../../../api-services/reservations/reservations-api.model';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import { ListSubjectsQueryDto, ListSubjectsRequest } from '../../../api-services/subjects/subjects-api.model';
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
 * Reservations of the student (GET Reservations/me): backend paging, backend filters (live, debounced)
 * and header sorting. Same list as the tutor screen, the counterpart is the tutor.
 * A Pending request can be withdrawn and an Approved or Paid lesson cancelled (PUT Lessons/{id}/cancel) while it has
 * not started (a Paid one is refunded in full); the backend checks every rule again and its error text is shown
 * (for example a refund failure 409 or payment.refund.tutorPaid). An Approved lesson with a Pending or Failed
 * payment can be paid in the pay dialog.
 */
@Component({
  selector: 'app-student-reservations',
  standalone: false,
  templateUrl: './student-reservations.component.html',
  styleUrl: './student-reservations.component.scss',
})
export class StudentReservationsComponent
  extends BaseListPagedComponent<ReservationListItemDto, ListMyReservationsRequest>
  implements OnInit
{
  private api = inject(ReservationsApiService);
  private lessonsApi = inject(LessonsApiService);
  private subjectsApi = inject(SubjectsApiService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = [
    'startTime',
    'tutor',
    'subject',
    'duration',
    'mode',
    'amount',
    'requested',
    'status',
    'payment',
    'actions',
  ];

  readonly statusOptions = RESERVATION_STATUS_OPTIONS;
  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly upcomingOptions = LESSON_UPCOMING_OPTIONS;
  readonly modeKey = lessonModeKey;
  readonly canMessage = reservationAllowsChat;

  subjects: ListSubjectsQueryDto[] = [];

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
              this.stopLoading(this.translate.instant('RESERVATIONS.STUDENT.ERROR_LOAD'));
              console.error('Load student reservations error:', err);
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
    // Explicit request: the backend default page size is 10 and there are more subjects.
    this.subjectsApi.list(new ListSubjectsRequest()).subscribe({
      next: (response) => (this.subjects = response.items),
      error: (err) => console.error('Load subjects error:', err),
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

  /** The lesson is still Scheduled and has not started (Sarajevo time). */
  private isFutureScheduled(row: ReservationListItemDto): boolean {
    const start = parseWallClock(row.startTime);
    return row.lessonStatus === LessonStatus.Scheduled && !!start && start.getTime() > sarajevoNow().getTime();
  }

  /**
   * Pending (not expired), Approved or Paid, the lesson still Scheduled and not started (Sarajevo time).
   * A Paid cancel is refunded in full by the backend. The backend checks every rule again.
   */
  canCancel(row: ReservationListItemDto): boolean {
    return (
      (row.status === ReservationStatus.Pending ||
        row.status === ReservationStatus.Approved ||
        row.status === ReservationStatus.Paid) &&
      !row.isExpired &&
      this.isFutureScheduled(row)
    );
  }

  /**
   * Approved, not expired, the lesson in the future and the payment Pending or Failed ("Retry" for Failed).
   * The status is only changed by the Stripe webhook; the backend checks every rule again when the intent is created.
   */
  canPay(row: ReservationListItemDto): boolean {
    return (
      row.status === ReservationStatus.Approved &&
      !row.isExpired &&
      this.isFutureScheduled(row) &&
      (row.paymentStatus === ReservationPaymentStatus.Pending || row.paymentStatus === ReservationPaymentStatus.Failed)
    );
  }

  isRetry(row: ReservationListItemDto): boolean {
    return row.paymentStatus === ReservationPaymentStatus.Failed;
  }

  /** Tooltip and dialog texts differ: a Pending request is withdrawn, an Approved lesson is cancelled, a Paid one is cancelled with a refund. */
  cancelKey(row: ReservationListItemDto): string {
    switch (row.status) {
      case ReservationStatus.Pending:
        return 'RESERVATIONS.WITHDRAW';
      case ReservationStatus.Paid:
        return 'RESERVATIONS.CANCEL_PAID';
      default:
        return 'RESERVATIONS.CANCEL_APPROVED';
    }
  }

  onPay(row: ReservationListItemDto): void {
    this.dialogHelper
      .openPayDialog({
        reservationId: row.id,
        subjectName: row.subjectName,
        tutorName: row.tutorName,
        dateText: this.dateText(row),
        retry: this.isRetry(row),
      })
      .subscribe((reload) => {
        if (reload) {
          this.loadPagedData();
        }
      });
  }

  onCancel(row: ReservationListItemDto): void {
    const key = this.cancelKey(row);

    this.dialogHelper
      .confirm(`${key}.TITLE`, `${key}.MESSAGE`, {
        subject: row.subjectName,
        tutor: row.tutorName,
        date: this.dateText(row),
      })
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.performCancel(row, key);
        }
      });
  }

  private performCancel(row: ReservationListItemDto, key: string): void {
    this.startLoading();

    this.lessonsApi.cancel(row.lessonId).subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', `${key}.SUCCESS`).subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Cancel reservation lesson error:', err);
        // 403, 404 and 409 (already started, not scheduled, paid) texts come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? `${key}.ERROR`)
          .subscribe();
        // The request may have changed meanwhile (for example the tutor approved or rejected it).
        this.loadPagedData();
      },
    });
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
