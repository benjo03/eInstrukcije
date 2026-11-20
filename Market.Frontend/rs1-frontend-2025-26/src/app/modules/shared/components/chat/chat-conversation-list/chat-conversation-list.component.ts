import { Component, computed, DestroyRef, inject, input, OnInit, output, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { catchError, debounceTime, distinctUntilChanged, finalize, map, of, startWith, switchMap, tap } from 'rxjs';
import { AuthFacadeService } from '../../../../../core/services/auth/auth-facade.service';
import { ChatHubService } from '../../../../../core/services/chat-hub.service';
import { MessagesApiService } from '../../../../../api-services/messages/messages-api.service';
import { ConversationDto, ListConversationsRequest, ListConversationsResponse, MessageDto } from '../../../../../api-services/messages/messages-api.model';
import { CHAT_CONVERSATIONS_PAGE_SIZE, CHAT_SEARCH_DEBOUNCE_MS } from '../../../../../core/constants/chat-constants';
import { isSameDay } from '../../../../../api-services/lessons/lesson-time';
import { isChatFocused } from '../chat-partner.model';

/**
 * My conversations: live search (backend), "load more" paging (backend), unread badge per row, last message preview.
 * The rows are kept up to date from the hub (ReceiveMessage / MessagesRead) without reloading the list.
 */
@Component({
  selector: 'app-chat-conversation-list',
  standalone: false,
  templateUrl: './chat-conversation-list.component.html',
  styleUrl: './chat-conversation-list.component.scss',
})
export class ChatConversationListComponent implements OnInit {
  private readonly api = inject(MessagesApiService);
  private readonly hub = inject(ChatHubService);
  private readonly auth = inject(AuthFacadeService);
  private readonly destroyRef = inject(DestroyRef);

  /** The user of the open conversation (highlighted; a message from them is read at once while the chat is focused). */
  readonly activeUserId = input<number | null>(null);
  readonly selected = output<ConversationDto>();
  readonly newConversation = output<void>();

  readonly search = new FormControl('', { nonNullable: true });
  readonly conversations = signal<ConversationDto[]>([]);
  readonly loading = signal(false);
  readonly loadingMore = signal(false);
  readonly error = signal(false);
  readonly hasMore = signal(false);
  readonly hasFilter = signal(false);

  private page = 1;
  private reloadRequested = false;
  private readonly myUserId = computed(() => this.auth.currentUser()?.userId ?? null);

  ngOnInit(): void {
    // Live filter: no search button. Every change goes to the backend (page 1).
    this.search.valueChanges
      .pipe(
        startWith(this.search.value),
        debounceTime(CHAT_SEARCH_DEBOUNCE_MS),
        map((value) => value.trim()),
        distinctUntilChanged(),
        tap((value) => this.hasFilter.set(value.length > 0)),
        switchMap(() => this.fetch(1)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((result) => this.showFirstPage(result));

    this.hub.messageReceived$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((m) => this.applyMessage(m));

    this.hub.messagesRead$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((event) => {
      // I read it (maybe in another tab): the badge of that row goes to 0.
      if (event.readerUserId === this.myUserId()) {
        this.clearUnread(event.otherUserId);
      }
    });

    // After an outage some pushes may have been missed.
    this.hub.reconnected$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.reload());
  }

  onSelect(conversation: ConversationDto): void {
    this.selected.emit(conversation);
  }

  loadMore(): void {
    if (this.loadingMore() || !this.hasMore()) {
      return;
    }
    this.loadingMore.set(true);
    this.fetch(this.page + 1)
      .pipe(finalize(() => this.loadingMore.set(false)))
      .subscribe((result) => {
        if (!result) {
          return;
        }
        this.page = result.currentPage;
        this.hasMore.set(result.currentPage < result.totalPages);
        // A row can move to the top while the user loads more: no duplicates.
        const known = new Set(this.conversations().map((c) => c.userId));
        this.conversations.update((rows) => [...rows, ...result.items.filter((c) => !known.has(c.userId))]);
      });
  }

  /** A message was sent or received (REST answer or hub push, the same message can come twice): one place updates the row. */
  applyMessage(message: MessageDto): void {
    const me = this.myUserId();
    const otherUserId = message.senderUserId === me ? message.receiverUserId : message.senderUserId;
    const rows = this.conversations();
    const index = rows.findIndex((r) => r.userId === otherUserId);

    // A new person (or a row hidden by the search): the server decides what the list shows.
    if (index < 0) {
      this.reload();
      return;
    }

    const row = rows[index];
    if (message.id <= row.lastMessageId) {
      return; // already applied
    }

    const incoming = message.senderUserId !== me;
    const seenNow = otherUserId === this.activeUserId() && isChatFocused();
    const updated: ConversationDto = {
      ...row,
      lastMessageId: message.id,
      lastMessage: message.content,
      lastMessageSenderUserId: message.senderUserId,
      lastMessageAtUtc: message.sentAtUtc,
      unreadCount: incoming && !seenNow ? row.unreadCount + 1 : row.unreadCount,
    };
    this.conversations.set([updated, ...rows.filter((_, i) => i !== index)]);
  }

  clearUnread(userId: number): void {
    this.conversations.update((rows) =>
      rows.map((r) => (r.userId === userId && r.unreadCount !== 0 ? { ...r, unreadCount: 0 } : r))
    );
  }

  isMine(conversation: ConversationDto): boolean {
    return conversation.lastMessageSenderUserId === this.myUserId();
  }

  isToday(iso: string): boolean {
    return isSameDay(new Date(iso), new Date());
  }

  /** Reloads page 1 with the current search (used when the list changed in a way a local update cannot show). */
  private reload(): void {
    if (this.reloadRequested) {
      return;
    }
    this.reloadRequested = true;
    this.fetch(1).subscribe((result) => {
      this.reloadRequested = false;
      this.showFirstPage(result);
    });
  }

  private fetch(page: number) {
    const request = new ListConversationsRequest();
    request.paging.page = page;
    request.paging.pageSize = CHAT_CONVERSATIONS_PAGE_SIZE;
    request.search = this.search.value.trim() || null;

    if (page === 1) {
      this.loading.set(true);
      this.error.set(false);
    }
    return this.api.listConversations(request).pipe(
      catchError(() => {
        this.error.set(true);
        return of(null);
      }),
      finalize(() => {
        if (page === 1) {
          this.loading.set(false);
          this.reloadRequested = false;
        }
      })
    );
  }

  private showFirstPage(result: ListConversationsResponse | null): void {
    if (!result) {
      return;
    }
    this.page = result.currentPage;
    this.hasMore.set(result.currentPage < result.totalPages);
    this.conversations.set(result.items);
  }
}
