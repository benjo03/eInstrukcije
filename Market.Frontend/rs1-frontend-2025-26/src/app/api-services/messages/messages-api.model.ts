import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// Every id in this file is a USER id (never a tutor id or a student id). Times are UTC strings with a "Z".

/**
 * Query of GET Messages/conversations: my conversations, newest last message first (fixed order).
 * Corresponds to: ListConversationsQuery.cs
 */
export class ListConversationsRequest extends BasePagedQuery {
  /** Name of the other user or text of the last message. */
  search?: string | null;
}

/** Corresponds to: ConversationDto.cs */
export interface ConversationDto {
  userId: number;
  fullName: string;
  profileImageUrl?: string | null;
  role: string;
  lastMessageId: number;
  lastMessage: string;
  lastMessageSenderUserId: number;
  lastMessageAtUtc: string;
  unreadCount: number;
}

/**
 * Query of GET Messages/contacts: people I may message now (an open reservation), ordered by name.
 * Corresponds to: ListContactsQuery.cs
 */
export class ListContactsRequest extends BasePagedQuery {
  search?: string | null;
}

/** Corresponds to: ContactDto.cs */
export interface ContactDto {
  userId: number;
  fullName: string;
  profileImageUrl?: string | null;
  role: string;
}

/**
 * Query of GET Messages/with/{userId}. The other user's id is in the route, not here.
 * Corresponds to: GetConversationQuery.cs
 */
export class GetConversationRequest extends BasePagedQuery {
  /** Text inside the messages. */
  search?: string | null;
  /** 'desc' (default, newest first) or 'asc' */
  sortDir: string = 'desc';
}

/** Corresponds to: MessageDto.cs. The same shape comes from REST and from the hub event ReceiveMessage. */
export interface MessageDto {
  id: number;
  senderUserId: number;
  receiverUserId: number;
  content: string;
  /** Send time, UTC with "Z". */
  sentAtUtc: string;
  isRead: boolean;
}

/** Body of POST Messages. The sender is the logged-in user (token). Corresponds to: SendMessageCommand.cs */
export interface SendMessageCommand {
  receiverUserId: number;
  /** Trimmed by the backend, 1 to 2000 characters. */
  content: string;
}

/** Corresponds to: UnreadCountDto.cs */
export interface UnreadCountDto {
  /** Unread messages sent to me. */
  total: number;
  /** Conversations with at least one unread message. */
  conversations: number;
}

/** Payload of the hub event MessagesRead (both users get it). */
export interface MessagesReadEvent {
  readerUserId: number;
  otherUserId: number;
}

export type ListConversationsResponse = PageResult<ConversationDto>;
export type ListContactsResponse = PageResult<ContactDto>;
export type GetConversationResponse = PageResult<MessageDto>;
