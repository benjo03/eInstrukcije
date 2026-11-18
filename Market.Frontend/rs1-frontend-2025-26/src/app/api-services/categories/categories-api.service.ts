import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ListCategoriesRequest, ListCategoriesResponse } from './categories-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class CategoriesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Categories`;
  private http = inject(HttpClient);

  /**
   * GET /Categories
   * List categories (anonymous endpoint, list only, D11).
   * To get all of them call list(new ListCategoriesRequest()); without an argument the backend page size is 10.
   */
  list(request?: ListCategoriesRequest): Observable<ListCategoriesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListCategoriesResponse>(this.baseUrl, { params });
  }
}
