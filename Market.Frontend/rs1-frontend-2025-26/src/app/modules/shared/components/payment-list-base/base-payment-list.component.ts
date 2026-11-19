import { DestroyRef, Directive, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Observable, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import {
  PAYMENT_COLUMN_BY_SORT,
  PAYMENT_CURRENCY,
  PAYMENT_SORT_BY_COLUMN,
  PAYMENT_STATUS_OPTIONS,
} from '../../../../core/constants/payment-constants';
import {
  ListMyPaymentsRequest,
  ListMyPaymentsResponse,
  PaymentListItemDto,
  ReservationPaymentStatus,
} from '../../../../api-services/payments/payments-api.model';

/** "Date from" after "Date to" is an error (backend: DateTo must not be before DateFrom). Values are yyyy-MM-dd. */
function dateRange(group: AbstractControl): ValidationErrors | null {
  const from = group.get('dateFrom')?.value as string | null;
  const to = group.get('dateTo')?.value as string | null;

  return from && to && from > to ? { dateRange: true } : null;
}

/** MaxAmount less than MinAmount is an error (backend: MaxAmount must not be less than MinAmount). */
function amountRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('minAmount')?.value as number | null;
  const max = group.get('maxAmount')?.value as number | null;

  return min !== null && max !== null && min !== undefined && max !== undefined && max < min
    ? { amountRange: true }
    : null;
}

/**
 * Shared logic of "My payments" (student) and "Earnings" (tutor): both endpoints take the same parameters
 * (PaymentListQueryBase): live debounced filters, header sorting and backend paging.
 * The subclass only says which endpoint to call and which error text to show.
 */
// An abstract directive (no selector): Angular needs a decorator on a base class that has lifecycle hooks.
@Directive({ standalone: false })
export abstract class BasePaymentListComponent
  extends BaseListPagedComponent<PaymentListItemDto, ListMyPaymentsRequest>
  implements OnInit
{
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  protected abstract fetch(request: ListMyPaymentsRequest): Observable<ListMyPaymentsResponse>;
  protected abstract readonly loadErrorKey: string;

  readonly statusOptions = PAYMENT_STATUS_OPTIONS;
  readonly currency = PAYMENT_CURRENCY;

  filterForm = this.fb.group(
    {
      search: ['', Validators.maxLength(100)],
      status: [null as ReservationPaymentStatus | null],
      dateFrom: [''],
      dateTo: [''],
      minAmount: [null as number | null, Validators.min(0)],
      maxAmount: [null as number | null, Validators.min(0)],
    },
    { validators: [dateRange, amountRange] }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  get sortColumn(): string {
    return PAYMENT_COLUMN_BY_SORT[this.request.sortBy] ?? 'lessonStart';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.fetch(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant(this.loadErrorKey));
              console.error('Load payments error:', err);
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
        // An invalid form (bad range, negative amount) is shown in the form and not sent.
        if (this.filterForm.invalid) return;

        this.request.search = value.search?.trim() || null;
        this.request.status = value.status ?? null;
        this.request.dateFrom = value.dateFrom || null;
        this.request.dateTo = value.dateTo || null;
        this.request.minAmount = value.minAmount ?? null;
        this.request.maxAmount = value.maxAmount ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = PAYMENT_SORT_BY_COLUMN[sort.active] ?? 'LessonStart';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      status: null,
      dateFrom: '',
      dateTo: '',
      minAmount: null,
      maxAmount: null,
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      (v.status ?? null) !== null ||
      v.dateFrom ||
      v.dateTo ||
      (v.minAmount ?? null) !== null ||
      (v.maxAmount ?? null) !== null
    );
  }
}
