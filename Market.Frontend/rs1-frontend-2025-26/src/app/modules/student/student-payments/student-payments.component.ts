import { Component, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  ListMyPaymentsRequest,
  ListMyPaymentsResponse,
} from '../../../api-services/payments/payments-api.model';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { BasePaymentListComponent } from '../../shared/components/payment-list-base/base-payment-list.component';

/**
 * "My payments" of the student (GET Payments/me): backend paging, live filters and header sorting.
 * Read only: paying is done on the reservations screen (pay dialog), and the payment status is only
 * changed by the verified Stripe webhook.
 */
@Component({
  selector: 'app-student-payments',
  standalone: false,
  templateUrl: './student-payments.component.html',
  styleUrl: './student-payments.component.scss',
})
export class StudentPaymentsComponent extends BasePaymentListComponent {
  private api = inject(PaymentsApiService);

  protected readonly loadErrorKey = 'PAYMENTS.MY.ERROR_LOAD';

  displayedColumns: string[] = ['tutor', 'subject', 'lessonStart', 'amount', 'status', 'paidAt', 'refunded'];

  constructor() {
    super();
    this.request = new ListMyPaymentsRequest();
    this.request.paging.pageSize = 10;
  }

  protected fetch(request: ListMyPaymentsRequest): Observable<ListMyPaymentsResponse> {
    return this.api.listMy(request);
  }
}
