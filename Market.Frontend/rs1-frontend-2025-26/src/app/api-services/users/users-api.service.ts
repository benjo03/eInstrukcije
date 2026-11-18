import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CheckUsernameQueryDto, CheckUsernameRequest, UploadMyProfileImageCommandDto } from './users-api.model';

@Injectable({
  providedIn: 'root'
})
export class UsersApiService {
  private readonly baseUrl = `${environment.apiUrl}/Users`;
  private http = inject(HttpClient);

  /**
   * GET /Users/check-username
   * Is the username free? (anonymous endpoint)
   */
  checkUsername(request: CheckUsernameRequest): Observable<CheckUsernameQueryDto> {
    const params = new HttpParams().set('username', request.username);
    return this.http.get<CheckUsernameQueryDto>(`${this.baseUrl}/check-username`, { params });
  }

  /**
   * POST /Users/me/profile-image
   * Replaces the profile image of the logged-in user (multipart, field name "file").
   */
  uploadMyProfileImage(file: File): Observable<UploadMyProfileImageCommandDto> {
    const body = new FormData();
    body.append('file', file);
    return this.http.post<UploadMyProfileImageCommandDto>(`${this.baseUrl}/me/profile-image`, body);
  }
}
