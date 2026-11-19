import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateLessonCommand,
  ListLessonsRequest,
  ListLessonsResponse,
  ListMyLessonsRequest,
  ListMyLessonsResponse,
  ListTutorBusySlotsRequest,
  ListTutorBusySlotsResponse,
  UpdateLessonStatusCommand,
} from './lessons-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class LessonsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Lessons`;
  private http = inject(HttpClient);

  /**
   * GET /Lessons
   * Admin list of all lessons. Pass an explicit request: without one the backend page size is 10.
   */
  list(request?: ListLessonsRequest): Observable<ListLessonsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListLessonsResponse>(this.baseUrl, { params });
  }

  /**
   * GET /Lessons/me
   * Own lessons of the logged-in tutor or student (an admin gets 403).
   * A week is From and To, "today" is From = To = today (yyyy-MM-dd).
   * A calendar passes an explicit page size (for example 500).
   */
  listMy(request?: ListMyLessonsRequest): Observable<ListMyLessonsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyLessonsResponse>(`${this.baseUrl}/me`, { params });
  }

  /**
   * GET /Lessons/tutor/{tutorId}/busy-slots
   * Booked time ranges of a tutor for the booking calendar (times only). From and To are required, at most 14 days.
   */
  listTutorBusySlots(tutorId: number, request: ListTutorBusySlotsRequest): Observable<ListTutorBusySlotsResponse> {
    const params = buildHttpParams(request as any);

    return this.http.get<ListTutorBusySlotsResponse>(`${this.baseUrl}/tutor/${tutorId}/busy-slots`, { params });
  }

  /**
   * POST /Lessons
   * A student books a lesson. Returns the new lesson id.
   * startTime / endTime are wall-clock strings without a zone (formatWallClock in lesson-time.ts).
   */
  create(payload: CreateLessonCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * PUT /Lessons/{id}/cancel
   * Cancels a scheduled lesson that has not started (tutor or student of the lesson, or admin).
   */
  cancel(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/cancel`, {});
  }

  /**
   * PUT /Lessons/{id}/status
   * Tutor owner or admin marks a finished scheduled lesson as Held or Missed.
   */
  updateStatus(id: number, payload: UpdateLessonStatusCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/status`, payload);
  }
}
