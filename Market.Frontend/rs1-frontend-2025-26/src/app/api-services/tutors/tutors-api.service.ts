import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GetMyTutorProfileQueryDto,
  GetTutorPublicProfileQueryDto,
  ListTutorsRequest,
  ListTutorsResponse,
  RegisterTutorCommand,
  SearchTutorsRequest,
  SearchTutorsResponse,
  UpdateMyTutorProfileCommand,
  UpdateTutorCommand,
} from './tutors-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class TutorsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Tutors`;
  private http = inject(HttpClient);

  /**
   * POST /Tutors/register
   * Public registration (anonymous). Returns the new tutor id only; there is no token.
   */
  register(payload: RegisterTutorCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/register`, payload);
  }

  /**
   * GET /Tutors/search
   * Public tutor search (anonymous). Pass an explicit request: without one the backend page size is 10.
   */
  search(request?: SearchTutorsRequest): Observable<SearchTutorsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<SearchTutorsResponse>(`${this.baseUrl}/search`, { params });
  }

  /**
   * GET /Tutors/{id}/public
   * Public tutor card (anonymous).
   */
  getPublic(id: number): Observable<GetTutorPublicProfileQueryDto> {
    return this.http.get<GetTutorPublicProfileQueryDto>(`${this.baseUrl}/${id}/public`);
  }

  /**
   * GET /Tutors/me
   * Profile of the logged-in tutor.
   */
  getMe(): Observable<GetMyTutorProfileQueryDto> {
    return this.http.get<GetMyTutorProfileQueryDto>(`${this.baseUrl}/me`);
  }

  /**
   * PUT /Tutors/me
   * Update the profile of the logged-in tutor.
   */
  updateMe(payload: UpdateMyTutorProfileCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  /**
   * GET /Tutors
   * List tutors (admin only). Pass an explicit request: without one the backend page size is 10.
   */
  list(request?: ListTutorsRequest): Observable<ListTutorsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListTutorsResponse>(this.baseUrl, { params });
  }

  /**
   * PUT /Tutors/{id}
   * Update a tutor (admin only).
   */
  update(id: number, payload: UpdateTutorCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Tutors/{id}
   * Delete a tutor (admin only).
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
