import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  PAYMENT_COLUMN_BY_SORT,
  PAYMENT_CURRENCY,
  PAYMENT_SORT_BY_COLUMN,
  PAYMENT_STATUS_OPTIONS,
} from '../../../core/constants/payment-constants';
import { amountRange, dateRange, PAYMENT_LIMITS } from '../../../core/validators/payment-validation';
import { ReservationPaymentStatus } from '../../../api-services/payments/payments-api.model';
import { ReservationPaymentsApiService } from '../../../api-services/reservation-payments/reservation-payments-api.service';
import {
  ListReservationPaymentsRequest,
  ReservationPaymentAdminDto,
} from '../../../api-services/reservation-payments/reservation-payments-api.model';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { ListTutorsQueryDto, ListTutorsRequest } from '../../../api-services/tutors/tutors-api.model';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import { ListStudentsQueryDto, ListStudentsRequest } from '../../../api-services/students/students-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { ReservationPaymentCreateComponent } from './reservation-payment-create/reservation-payment-create.component';
import {
  ReservationPaymentEditComponent,
  ReservationPaymentEditDialogData,
} from './reservation-payment-edit/reservation-payment-edit.component';

/**
 * All reservation payments (admin, GET ReservationPayments): backend paging, 9 backend filters (live, debounced),
 * header sorting on the 7 backend sort fields, create, edit (note and tutor-paid flag) and delete.
 * The payment status is read-only (D24): only the verified Stripe webhook changes it.
 */
@Component({
  selector: 'app-admin-reservation-payments',
  standalone: false,
  templateUrl: './reservation-payments.component.html',
  styleUrl: './reservation-payments.component.scss',
})
export class AdminReservationPaymentsComponent
  extends BaseListPagedComponent<ReservationPaymentAdminDto, ListReservationPaymentsRequest>
  implements OnInit
{
  private api = inject(ReservationPaymentsApiService);
  private tutorsApi = inject(TutorsApiService);
  private studentsApi = inject(StudentsApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = [
    'student',
    'tutor',
    'subject',
    'lessonStart',
    'amount',
    'currency',
    'status',
    'tutorExpensesPaid',
    'paidAt',
    'refunded',
    'created',
    'actions',
  ];

  readonly statusOptions = PAYMENT_STATUS_OPTIONS;
  readonly defaultCurrency = PAYMENT_CURRENCY;

  tutors: ListTutorsQueryDto[] = [];
  students: ListStudentsQueryDto[] = [];

  filterForm = this.fb.group(
    {
      search: ['', Validators.maxLength(PAYMENT_LIMITS.searchMaxLength)],
      status: [null as ReservationPaymentStatus | null],
      studentId: [null as number | null],
      tutorId: [null as number | null],
      // Native date inputs give "yyyy-MM-dd" strings, the format of DateFrom and DateTo (no Date, no time zone).
      dateFrom: [''],
      dateTo: [''],
      minAmount: [null as number | null, Validators.min(0)],
      maxAmount: [null as number | null, Validators.min(0)],
      tutorExpensesPaid: [null as boolean | null],
    },
    { validators: [dateRange, amountRange] }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListReservationPaymentsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return PAYMENT_COLUMN_BY_SORT[this.request.sortBy] ?? 'lessonStart';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.list(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('RESERVATION_PAYMENTS.ADMIN.ERROR_LOAD'));
              console.error('Load reservation payments error:', err);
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
        // An invalid form (bad range, negative amount, long search) is shown in the form and not sent.
        if (this.filterForm.invalid) return;

        this.request.search = value.search?.trim() || null;
        this.request.status = value.status ?? null;
        this.request.studentId = value.studentId ?? null;
        this.request.tutorId = value.tutorId ?? null;
        this.request.dateFrom = value.dateFrom || null;
        this.request.dateTo = value.dateTo || null;
        this.request.minAmount = value.minAmount ?? null;
        this.request.maxAmount = value.maxAmount ?? null;
        this.request.tutorExpensesPaid = value.tutorExpensesPaid ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadFilterLists();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private loadFilterLists(): void {
    // Explicit requests (page size 1000): the backend default page size is 10 and there are more rows.
    this.tutorsApi.list(new ListTutorsRequest()).subscribe({
      next: (response) => (this.tutors = response.items),
      error: (err) => console.error('Load tutors error:', err),
    });
    this.studentsApi.list(new ListStudentsRequest()).subscribe({
      next: (response) => (this.students = response.items),
      error: (err) => console.error('Load students error:', err),
    });
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = PAYMENT_SORT_BY_COLUMN[sort.active] ?? 'LessonStart';
    this.request.sortDir = sort.direction === 'asc' ? 'asc' : 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      status: null,
      studentId: null,
      tutorId: null,
      dateFrom: '',
      dateTo: '',
      minAmount: null,
      maxAmount: null,
      tutorExpensesPaid: null,
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      (v.status ?? null) !== null ||
      v.studentId ||
      v.tutorId ||
      v.dateFrom ||
      v.dateTo ||
      (v.minAmount ?? null) !== null ||
      (v.maxAmount ?? null) !== null ||
      (v.tutorExpensesPaid ?? null) !== null
    );
  }

  // === Actions ===

  onCreate(): void {
    this.dialog
      .open(ReservationPaymentCreateComponent, {
        width: '560px',
        maxWidth: '95vw',
        panelClass: 'reservation-payment-dialog',
        autoFocus: true,
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'RESERVATION_PAYMENTS.CREATE.SUCCESS').subscribe();
          this.loadPagedData();
        }
      });
  }

  onEdit(payment: ReservationPaymentAdminDto): void {
    const data: ReservationPaymentEditDialogData = { payment };

    this.dialog
      .open(ReservationPaymentEditComponent, {
        width: '680px',
        maxWidth: '95vw',
        panelClass: 'reservation-payment-dialog',
        autoFocus: true,
        data,
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'RESERVATION_PAYMENTS.EDIT.SUCCESS').subscribe();
          this.loadPagedData();
        }
      });
  }

  /** Same rule as the backend: a Pending payment without a card payment (intent), or a Cancelled one. */
  canDelete(payment: ReservationPaymentAdminDto): boolean {
    return (
      payment.status === ReservationPaymentStatus.Cancelled ||
      (payment.status === ReservationPaymentStatus.Pending && !payment.stripePaymentIntentId)
    );
  }

  onDelete(payment: ReservationPaymentAdminDto): void {
    this.dialogHelper
      .confirm('RESERVATION_PAYMENTS.DELETE.TITLE', 'RESERVATION_PAYMENTS.DELETE.MESSAGE', {
        subject: payment.subjectName,
        student: payment.studentName,
        tutor: payment.tutorName,
      })
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.performDelete(payment);
        }
      });
  }

  private performDelete(payment: ReservationPaymentAdminDto): void {
    this.startLoading();

    this.api.delete(payment.id).subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'RESERVATION_PAYMENTS.DELETE.SUCCESS').subscribe();
        // The last row of the last page is gone: go one page back.
        if (this.items.length === 1 && this.paging.page > 1) {
          this.paging.page -= 1;
        }
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Delete reservation payment error:', err);
        // 404 and 409 (the payment changed meanwhile) texts come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'RESERVATION_PAYMENTS.DELETE.ERROR')
          .subscribe();
        // The payment may have changed meanwhile (for example paid through Stripe).
        this.loadPagedData();
      },
    });
  }
}
