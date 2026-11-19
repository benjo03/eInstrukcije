import { Component, Input } from '@angular/core';
import { ReservationStatus } from '../../../../api-services/reservations/reservations-api.model';
import { reservationStatusKey } from '../../../../core/constants/reservation-constants';

/**
 * Badge of a reservation status (Pending, Approved, Paid, Rejected, Cancelled) and, optionally, the
 * "Expired" badge next to it. One place for the colours, used by the tutor and the student screens.
 */
@Component({
  selector: 'app-reservation-status-badge',
  standalone: false,
  templateUrl: './reservation-status-badge.component.html',
  styleUrl: './reservation-status-badge.component.scss',
})
export class ReservationStatusBadgeComponent {
  @Input() status: ReservationStatus | null | undefined;
  /** Pending and the lesson has already started: adds the "Expired" badge. */
  @Input() expired: boolean | null | undefined = false;

  readonly statusKey = reservationStatusKey;
}
