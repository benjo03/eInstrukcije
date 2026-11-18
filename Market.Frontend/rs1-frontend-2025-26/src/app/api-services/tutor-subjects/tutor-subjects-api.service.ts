import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AddMyTutorSubjectCommand,
  ListMyTutorSubjectsRequest,
  ListMyTutorSubjectsResponse,
} from './tutor-subjects-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class TutorSubjectsApiService {
  private readonly baseUrl = `${environment.apiUrl}/TutorSubjects`;
  private http = inject(HttpClient);

  /**
   * GET /TutorSubjects/me
   * Subjects of the logged-in tutor (tutor only). Pass an explicit request: without one the backend page size is 10.
   */
  listMy(request?: ListMyTutorSubjectsRequest): Observable<ListMyTutorSubjectsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListMyTutorSubjectsResponse>(`${this.baseUrl}/me`, { params });
  }

  /**
   * POST /TutorSubjects/me
   * Add a subject (optionally with categories) to the logged-in tutor.
   */
  addMy(payload: AddMyTutorSubjectCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/me`, payload);
  }

  /**
   * DELETE /TutorSubjects/me/{id}
   * Remove one of the logged-in tutor's subject rows.
   */
  removeMy(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/me/${id}`);
  }
}
