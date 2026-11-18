import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  GetMyStudentProfileQueryDto,
  GetStudentByIdQueryDto,
  ListStudentsRequest,
  ListStudentsResponse,
  RegisterStudentCommand,
  UpdateMyStudentProfileCommand,
  UpdateStudentCommand,
} from './students-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class StudentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Students`;
  private http = inject(HttpClient);

  /**
   * POST /Students/register
   * Public registration (anonymous). Returns the new student id only; there is no token.
   */
  register(payload: RegisterStudentCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(`${this.baseUrl}/register`, payload);
  }

  /**
   * GET /Students/me
   * Profile of the logged-in student.
   */
  getMe(): Observable<GetMyStudentProfileQueryDto> {
    return this.http.get<GetMyStudentProfileQueryDto>(`${this.baseUrl}/me`);
  }

  /**
   * PUT /Students/me
   * Update the profile of the logged-in student.
   */
  updateMe(payload: UpdateMyStudentProfileCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  /**
   * GET /Students
   * List students (admin only). Pass an explicit request: without one the backend page size is 10.
   */
  list(request?: ListStudentsRequest): Observable<ListStudentsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListStudentsResponse>(this.baseUrl, { params });
  }

  /**
   * GET /Students/{id}
   * One student (admin only).
   */
  getById(id: number): Observable<GetStudentByIdQueryDto> {
    return this.http.get<GetStudentByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * PUT /Students/{id}
   * Update a student (admin only).
   */
  update(id: number, payload: UpdateStudentCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Students/{id}
   * Delete a student (admin only).
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
