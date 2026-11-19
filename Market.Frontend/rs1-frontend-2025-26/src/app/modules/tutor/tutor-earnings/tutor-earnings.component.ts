import { Component, inject, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import {
  GetEarningsSummaryQueryDto,
  ListMyEarningsRequest,
  ListMyPaymentsRequest,
  ListMyPaymentsResponse,
} from '../../../api-services/payments/payments-api.model';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { BasePaymentListComponent } from '../../shared/components/payment-list-base/base-payment-list.component';

/**
 * Earnings of the tutor: a summary card row (GET Payments/earnings/summary) and the list of the tutor's payments
 * (GET Payments/earnings) with backend paging, live filters and header sorting. Read only.
 */
@Component({
  selector: 'app-tutor-earnings',
  standalone: false,
  templateUrl: './tutor-earnings.component.html',
  styleUrl: './tutor-earnings.component.scss',
})
export class TutorEarningsComponent extends BasePaymentListComponent implements OnInit {
  private api = inject(PaymentsApiService);

  protected readonly loadErrorKey = 'PAYMENTS.EARNINGS.ERROR_LOAD';

  displayedColumns: string[] = ['student', 'subject', 'lessonStart', 'amount', 'share', 'status', 'paidAt', 'refunded'];

  summary: GetEarningsSummaryQueryDto | null = null;
  summaryError = false;

  constructor() {
    super();
    this.request = new ListMyEarningsRequest();
    this.request.paging.pageSize = 10;
  }

  override ngOnInit(): void {
    super.ngOnInit();
    this.loadSummary();
  }

  protected fetch(request: ListMyPaymentsRequest): Observable<ListMyPaymentsResponse> {
    return this.api.listEarnings(request);
  }

  loadSummary(): void {
    this.summaryError = false;
    this.api.getEarningsSummary().subscribe({
      next: (summary) => (this.summary = summary),
      error: (err) => {
        this.summaryError = true;
        console.error('Load earnings summary error:', err);
      },
    });
  }
}
