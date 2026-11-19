import { Component, Input } from '@angular/core';
import { ReservationPaymentStatus } from '../../../../api-services/payments/payments-api.model';
import { paymentStatusKey } from '../../../../core/constants/payment-constants';

/**
 * Badge of a payment status (Pending, Succeeded, Failed, Refunded, Cancelled). Shows nothing without a status
 * (a reservation that has no payment yet). One place for the colours, shared by the student screens.
 */
@Component({
  selector: 'app-payment-status-badge',
  standalone: false,
  templateUrl: './payment-status-badge.component.html',
  styleUrl: './payment-status-badge.component.scss',
})
export class PaymentStatusBadgeComponent {
  @Input() status: ReservationPaymentStatus | null | undefined;

  readonly statusKey = paymentStatusKey;
}
