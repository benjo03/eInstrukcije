import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { forkJoin } from 'rxjs';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../../../core/models/api-error';
import { PAYMENT_LIMITS } from '../../../../core/validators/payment-validation';
import { LessonsApiService } from '../../../../api-services/lessons/lessons-api.service';
import { LessonListItemDto, ListLessonsRequest } from '../../../../api-services/lessons/lessons-api.model';
import { ReservationStatus } from '../../../../api-services/reservations/reservations-api.model';
import { ReservationPaymentsApiService } from '../../../../api-services/reservation-payments/reservation-payments-api.service';
import {
  CreateReservationPaymentCommand,
  ListReservationPaymentsRequest,
} from '../../../../api-services/reservation-payments/reservation-payments-api.model';

/**
 * Creates the payment of an Approved reservation that has none (a backfill; approving normally creates it).
 * The request holds the reservation id and an optional note only: the amount is calculated and the payment starts Pending.
 *
 * There is no endpoint that lists reservations for the admin, so the choices come from two existing lists:
 * the admin lessons list (every row has reservationId and reservationStatus) filtered on Approved, minus the reservations
 * that already appear in the payments list. The backend still answers 409 if a payment exists.
 */
@Component({
  selector: 'app-reservation-payment-create',
  standalone: false,
  templateUrl: './reservation-payment-create.component.html',
  styleUrl: './reservation-payment-create.component.scss',
})
export class ReservationPaymentCreateComponent extends BaseFormComponent<never> implements OnInit {
  private dialogRef = inject(MatDialogRef<ReservationPaymentCreateComponent>);
  private api = inject(ReservationPaymentsApiService);
  private lessonsApi = inject(LessonsApiService);
  private fb = inject(FormBuilder);

  readonly limits = PAYMENT_LIMITS;

  /** Approved reservations without a payment (as far as the two lists show). */
  choices: LessonListItemDto[] = [];
  isLoadingChoices = true;
  loadError = false;
  /** Message from the backend (400 validation, 404, 409) shown above the buttons. */
  serverError: string | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.form = this.fb.group({
      // ReservationId > 0 (CreateReservationPaymentCommandValidator)
      reservationId: [null as number | null, [Validators.required, Validators.min(1)]],
      // AdminNote at most 500 characters
      adminNote: ['', Validators.maxLength(PAYMENT_LIMITS.adminNoteMaxLength)],
    });

    this.loadChoices();
    this.initForm(false);
  }

  private loadChoices(): void {
    // Explicit requests (page size 1000): the backend default page size is 10.
    const lessons = new ListLessonsRequest();
    lessons.sortBy = 'StartTime';
    lessons.sortDir = 'desc';

    forkJoin({
      lessons: this.lessonsApi.list(lessons),
      payments: this.api.list(new ListReservationPaymentsRequest()),
    }).subscribe({
      next: ({ lessons, payments }) => {
        const paid = new Set(payments.items.map((p) => p.reservationId));
        this.choices = lessons.items.filter(
          (l) =>
            l.reservationId != null &&
            l.reservationStatus === ReservationStatus.Approved &&
            !paid.has(l.reservationId)
        );
        this.isLoadingChoices = false;
      },
      error: (err) => {
        this.isLoadingChoices = false;
        this.loadError = true;
        console.error('Load reservations error:', err);
      },
    });
  }

  protected loadData(): void {}

  protected save(): void {
    const v = this.form.value;
    const payload: CreateReservationPaymentCommand = {
      reservationId: Number(v.reservationId),
      adminNote: (v.adminNote ?? '').trim() || null,
    };

    this.isSaving = true;
    this.serverError = null;

    this.api.create(payload).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
        console.error('Create reservation payment error:', err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
