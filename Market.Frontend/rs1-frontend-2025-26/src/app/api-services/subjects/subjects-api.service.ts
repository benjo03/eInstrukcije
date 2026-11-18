import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateSubjectCommand,
  GetSubjectByIdQueryDto,
  ListSubjectsRequest,
  ListSubjectsResponse,
  UpdateSubjectCommand,
} from './subjects-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class SubjectsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Subjects`;
  private http = inject(HttpClient);

  /**
   * GET /Subjects
   * List subjects (anonymous endpoint). Pass an explicit request: without one the backend page size is 10.
   */
  list(request?: ListSubjectsRequest): Observable<ListSubjectsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListSubjectsResponse>(this.baseUrl, { params });
  }

  /**
   * GET /Subjects/{id}
   * Get a single subject (admin only).
   */
  getById(id: number): Observable<GetSubjectByIdQueryDto> {
    return this.http.get<GetSubjectByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Subjects
   * Create a subject (admin only).
   */
  create(payload: CreateSubjectCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * PUT /Subjects/{id}
   * Update a subject (admin only).
   */
  update(id: number, payload: UpdateSubjectCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Subjects/{id}
   * Delete a subject (admin only).
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
