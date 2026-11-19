import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../../../core/models/api-error';
import { PAYMENT_CURRENCY } from '../../../../core/constants/payment-constants';
import { PAYMENT_LIMITS } from '../../../../core/validators/payment-validation';
import { ReservationPaymentStatus } from '../../../../api-services/payments/payments-api.model';
import { ReservationPaymentsApiService } from '../../../../api-services/reservation-payments/reservation-payments-api.service';
import {
  ReservationPaymentAdminDto,
  UpdateReservationPaymentCommand,
} from '../../../../api-services/reservation-payments/reservation-payments-api.model';

export interface ReservationPaymentEditDialogData {
  payment: ReservationPaymentAdminDto;
}

/**
 * Edit of a reservation payment (D24): only AdminNote (max 500) and TutorExpensesPaid can be changed, everything else
 * is shown read-only. The checkbox is enabled only while the payment is Succeeded (backend rule, 409 otherwise).
 */
@Component({
  selector: 'app-reservation-payment-edit',
  standalone: false,
  templateUrl: './reservation-payment-edit.component.html',
  styleUrl: './reservation-payment-edit.component.scss',
})
export class ReservationPaymentEditComponent extends BaseFormComponent<ReservationPaymentAdminDto> implements OnInit {
  private dialogRef = inject(MatDialogRef<ReservationPaymentEditComponent>);
  private data = inject<ReservationPaymentEditDialogData>(MAT_DIALOG_DATA);
  private api = inject(ReservationPaymentsApiService);
  private fb = inject(FormBuilder);

  readonly limits = PAYMENT_LIMITS;
  readonly defaultCurrency = PAYMENT_CURRENCY;

  payment!: ReservationPaymentAdminDto;
  /** Message from the backend (400 validation, 404, 409) shown above the buttons. */
  serverError: string | null = null;
  isSaving = false;

  /** The tutor can only be marked as paid for money that was received and not given back. */
  get canMarkTutorPaid(): boolean {
    return this.payment.status === ReservationPaymentStatus.Succeeded;
  }

  ngOnInit(): void {
    this.payment = this.data.payment;
    this.model = this.payment;

    this.form = this.fb.group({
      adminNote: [this.payment.adminNote ?? '', Validators.maxLength(PAYMENT_LIMITS.adminNoteMaxLength)],
      tutorExpensesPaid: [{ value: this.payment.tutorExpensesPaid, disabled: !this.canMarkTutorPaid }],
    });

    this.initForm(true);
  }

  /** The row from the list already holds every field, so there is nothing to load. */
  protected loadData(): void {}

  protected save(): void {
    // getRawValue: a disabled checkbox keeps its stored value (the backend accepts an unchanged value in any status).
    const v = this.form.getRawValue();
    const payload: UpdateReservationPaymentCommand = {
      adminNote: (v.adminNote ?? '').trim() || null,
      tutorExpensesPaid: !!v.tutorExpensesPaid,
    };

    this.isSaving = true;
    this.serverError = null;

    this.api.update(this.payment.id, payload).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
        console.error('Save reservation payment error:', err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
