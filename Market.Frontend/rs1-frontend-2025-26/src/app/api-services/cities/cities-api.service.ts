import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ListCitiesRequest, ListCitiesResponse } from './cities-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class CitiesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Cities`;
  private http = inject(HttpClient);

  /**
   * GET /Cities
   * List cities with optional search and paging.
   */
  list(request?: ListCitiesRequest): Observable<ListCitiesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListCitiesResponse>(this.baseUrl, {
      params,
    });
  }
}
