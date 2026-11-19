import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ListMyReservationsRequest, ListMyReservationsResponse } from './reservations-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class ReservationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Reservations`;
  private http = inject(HttpClient);

  /**
   * GET /Reservations/me
   * Own reservations of the logged-in tutor or student (an admin gets 403).
   * Pass an explicit request: without one the backend page size is 10.
   */
  listMy(request?: ListMyReservationsRequest): Observable<ListMyReservationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyReservationsResponse>(`${this.baseUrl}/me`, { params });
  }

  /**
   * PUT /Reservations/{id}/approve
   * The tutor of the reservation approves a Pending request that has not expired.
   */
  approve(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/approve`, {});
  }

  /**
   * PUT /Reservations/{id}/reject
   * The tutor of the reservation rejects a Pending request; the lesson is cancelled and the slot is free.
   */
  reject(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/reject`, {});
  }
}
