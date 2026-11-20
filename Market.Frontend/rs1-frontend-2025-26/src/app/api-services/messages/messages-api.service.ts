import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetConversationRequest,
  GetConversationResponse,
  ListContactsRequest,
  ListContactsResponse,
  ListConversationsRequest,
  ListConversationsResponse,
  MessageDto,
  SendMessageCommand,
  UnreadCountDto,
} from './messages-api.model';

/** 1:1 with MessagesController. No business logic here. */
@Injectable({
  providedIn: 'root',
})
export class MessagesApiService {
  private readonly baseUrl = `${environment.apiUrl}/Messages`;
  private http = inject(HttpClient);

  /** GET /Messages/conversations: one row per other user. Pass an explicit request (the backend default page size is 10). */
  listConversations(request?: ListConversationsRequest): Observable<ListConversationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListConversationsResponse>(`${this.baseUrl}/conversations`, { params });
  }

  /** GET /Messages/contacts: the people I may message now. */
  listContacts(request?: ListContactsRequest): Observable<ListContactsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListContactsResponse>(`${this.baseUrl}/contacts`, { params });
  }

  /** GET /Messages/unread-count */
  getUnreadCount(): Observable<UnreadCountDto> {
    return this.http.get<UnreadCountDto>(`${this.baseUrl}/unread-count`);
  }

  /** GET /Messages/with/{userId}: the history with one user, newest first by default. */
  getConversation(userId: number, request?: GetConversationRequest): Observable<GetConversationResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<GetConversationResponse>(`${this.baseUrl}/with/${userId}`, { params });
  }

  /** POST /Messages: the saved message. A refused send is a 409 with the reason in the message text. */
  send(command: SendMessageCommand): Observable<MessageDto> {
    return this.http.post<MessageDto>(this.baseUrl, command);
  }

  /** PUT /Messages/with/{userId}/read: marks what that user sent to me as read. */
  markRead(userId: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/with/${userId}/read`, {});
  }
}
