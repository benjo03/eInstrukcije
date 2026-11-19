import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateReservationPaymentCommand,
  CreateReservationPaymentCommandDto,
  ListReservationPaymentsRequest,
  ListReservationPaymentsResponse,
  ReservationPaymentAdminDto,
  UpdateReservationPaymentCommand,
} from './reservation-payments-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

/** 1:1 with ReservationPaymentsController (admin only). No business logic: the status is only changed by the Stripe webhook. */
@Injectable({
  providedIn: 'root',
})
export class ReservationPaymentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/ReservationPayments`;
  private http = inject(HttpClient);

  /** GET /ReservationPayments - pass an explicit request: without one the backend page size is 10. */
  list(request?: ListReservationPaymentsRequest): Observable<ListReservationPaymentsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListReservationPaymentsResponse>(this.baseUrl, { params });
  }

  /** GET /ReservationPayments/{id} */
  getById(id: number): Observable<ReservationPaymentAdminDto> {
    return this.http.get<ReservationPaymentAdminDto>(`${this.baseUrl}/${id}`);
  }

  /** POST /ReservationPayments - 404 reservation, 409 not approved or already has a payment. */
  create(payload: CreateReservationPaymentCommand): Observable<CreateReservationPaymentCommandDto> {
    return this.http.post<CreateReservationPaymentCommandDto>(this.baseUrl, payload);
  }

  /** PUT /ReservationPayments/{id} - AdminNote and TutorExpensesPaid only. */
  update(id: number, payload: UpdateReservationPaymentCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /** DELETE /ReservationPayments/{id} - 409 unless the payment is Pending without an intent, or Cancelled. */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
