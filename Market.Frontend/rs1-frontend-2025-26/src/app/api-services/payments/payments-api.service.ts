import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreatePaymentIntentCommandDto,
  GetEarningsSummaryQueryDto,
  GetPaymentConfigQueryDto,
  GetPaymentStatusQueryDto,
  ListMyEarningsRequest,
  ListMyPaymentsRequest,
  ListMyPaymentsResponse,
} from './payments-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

/** 1:1 with PaymentsController. No business logic: the payment status is only changed by the verified webhook. */
@Injectable({
  providedIn: 'root',
})
export class PaymentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Payments`;
  private http = inject(HttpClient);

  /** GET /Payments/config (student) - the Stripe publishable key. */
  getConfig(): Observable<GetPaymentConfigQueryDto> {
    return this.http.get<GetPaymentConfigQueryDto>(`${this.baseUrl}/config`);
  }

  /**
   * POST /Payments/reservations/{reservationId}/intent (student, no body).
   * Creates or reuses the card payment of an Approved reservation; the amount is calculated by the server.
   */
  createIntent(reservationId: number): Observable<CreatePaymentIntentCommandDto> {
    return this.http.post<CreatePaymentIntentCommandDto>(`${this.baseUrl}/reservations/${reservationId}/intent`, null);
  }

  /** GET /Payments/reservations/{reservationId} (student) - own payment of a reservation, polled by the pay dialog. */
  getForReservation(reservationId: number): Observable<GetPaymentStatusQueryDto> {
    return this.http.get<GetPaymentStatusQueryDto>(`${this.baseUrl}/reservations/${reservationId}`);
  }

  /**
   * GET /Payments/me (student) - own payments.
   * Pass an explicit request: without one the backend page size is 10.
   */
  listMy(request?: ListMyPaymentsRequest): Observable<ListMyPaymentsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyPaymentsResponse>(`${this.baseUrl}/me`, { params });
  }

  /** GET /Payments/earnings (tutor) - the tutor's payments. */
  listEarnings(request?: ListMyEarningsRequest): Observable<ListMyPaymentsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyPaymentsResponse>(`${this.baseUrl}/earnings`, { params });
  }

  /** GET /Payments/earnings/summary (tutor) - totals of the tutor's payments. */
  getEarningsSummary(): Observable<GetEarningsSummaryQueryDto> {
    return this.http.get<GetEarningsSummaryQueryDto>(`${this.baseUrl}/earnings/summary`);
  }
}
