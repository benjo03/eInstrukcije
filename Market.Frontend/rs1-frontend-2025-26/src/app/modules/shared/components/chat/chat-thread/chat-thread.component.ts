import { Component, computed, DestroyRef, effect, ElementRef, HostListener, inject, input, OnInit, output, signal, untracked, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { finalize } from 'rxjs';
import { AuthFacadeService } from '../../../../../core/services/auth/auth-facade.service';
import { ChatHubService } from '../../../../../core/services/chat-hub.service';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { extractApiErrorMessage } from '../../../../../core/models/api-error';
import { chatContentValidator } from '../../../../../core/validators/chat-validation';
import { CHAT_MAX_LENGTH, CHAT_MESSAGES_PAGE_SIZE, CHAT_STICK_TO_BOTTOM_PX } from '../../../../../core/constants/chat-constants';
import { MessagesApiService } from '../../../../../api-services/messages/messages-api.service';
import { GetConversationRequest, MessageDto } from '../../../../../api-services/messages/messages-api.model';
import { addDays, isSameDay } from '../../../../../api-services/lessons/lesson-time';
import { ChatPartner, isChatFocused } from '../chat-partner.model';

interface DayGroup {
  day: Date;
  messages: MessageDto[];
}

/**
 * The open conversation. History comes newest first from the API and is shown oldest to newest.
 * One function (upsert) is the only way a message enters the list, so the REST answer and the hub push of the
 * same message (same id) never show twice. Nothing is shown before the server has answered.
 */
@Component({
  selector: 'app-chat-thread',
  standalone: false,
  templateUrl: './chat-thread.component.html',
  styleUrl: './chat-thread.component.scss',
})
export class ChatThreadComponent implements OnInit {
  private readonly api = inject(MessagesApiService);
  private readonly hub = inject(ChatHubService);
  private readonly auth = inject(AuthFacadeService);
  private readonly toaster = inject(ToasterService);
  private readonly translate = inject(TranslateService);
  private readonly destroyRef = inject(DestroyRef);

  readonly partner = input.required<ChatPartner>();
  readonly back = output<void>();
  readonly messageSent = output<MessageDto>();
  readonly readMarked = output<number>();

  readonly maxLength = CHAT_MAX_LENGTH;
  readonly content = new FormControl('', { nonNullable: true, validators: [chatContentValidator()] });

  /** Oldest to newest, unique by id. */
  readonly messages = signal<MessageDto[]>([]);
  readonly loading = signal(false);
  readonly loadingOlder = signal(false);
  readonly loadError = signal(false);
  readonly hasOlder = signal(false);
  readonly sending = signal(false);
  readonly newMessageChip = signal(false);

  private readonly scroller = viewChild<ElementRef<HTMLElement>>('scroller');
  private readonly box = viewChild<ElementRef<HTMLTextAreaElement>>('messageInput');

  private readonly myUserId = computed(() => this.auth.currentUser()?.userId ?? null);
  private page = 1;
  private loadSeq = 0;
  private needsRead = false;
  private markingRead = false;

  /** Messages grouped by (local) day for the day separators. */
  readonly groups = computed<DayGroup[]>(() => {
    const groups: DayGroup[] = [];
    for (const message of this.messages()) {
      const day = new Date(message.sentAtUtc);
      const last = groups[groups.length - 1];
      if (last && isSameDay(last.day, day)) {
        last.messages.push(message);
      } else {
        groups.push({ day, messages: [message] });
      }
    }
    return groups;
  });

  /** Characters after trimming, as the backend counts them. */
  get length(): number {
    return this.content.value.trim().length;
  }

  constructor() {
    // A different person: reset and load the newest page.
    effect(() => {
      const partner = this.partner();
      untracked(() => this.open(partner));
    });
  }

  ngOnInit(): void {
    this.hub.messageReceived$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((m) => this.onHubMessage(m));

    this.hub.messagesRead$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((event) => {
      const partnerId = this.partner().userId;
      if (event.readerUserId === partnerId && event.otherUserId === this.myUserId()) {
        // The other person read my messages ("seen").
        this.messages.update((list) =>
          list.map((m) => (m.senderUserId === this.myUserId() && !m.isRead ? { ...m, isRead: true } : m))
        );
      } else if (event.readerUserId === this.myUserId() && event.otherUserId === partnerId) {
        this.needsRead = false; // read in another tab
      }
    });

    // After an outage: merge the newest page by id, nothing is lost and nothing doubles.
    this.hub.reconnected$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => this.refreshNewest());
  }

  @HostListener('window:focus')
  @HostListener('document:visibilitychange')
  onFocusChange(): void {
    this.markReadIfNeeded();
  }

  // ---------------------------------------------------------------------------
  // Loading
  // ---------------------------------------------------------------------------

  private open(partner: ChatPartner): void {
    const seq = ++this.loadSeq;
    this.messages.set([]);
    this.page = 1;
    this.hasOlder.set(false);
    this.loadError.set(false);
    this.newMessageChip.set(false);
    this.content.reset('');
    this.needsRead = partner.unreadCount > 0;
    this.loading.set(true);

    this.api
      .getConversation(partner.userId, this.historyRequest(1))
      .pipe(finalize(() => seq === this.loadSeq && this.loading.set(false)))
      .subscribe({
        next: (result) => {
          if (seq !== this.loadSeq) {
            return; // another conversation was opened meanwhile
          }
          this.page = result.currentPage;
          this.hasOlder.set(result.currentPage < result.totalPages);
          for (const message of result.items) {
            this.upsert(message);
          }
          if (this.messages().some((m) => m.senderUserId === partner.userId && !m.isRead)) {
            this.needsRead = true;
          }
          this.scrollToBottomSoon();
          this.markReadIfNeeded();
        },
        error: () => seq === this.loadSeq && this.loadError.set(true),
      });
  }

  retry(): void {
    this.open(this.partner());
  }

  loadOlder(): void {
    if (this.loadingOlder() || !this.hasOlder()) {
      return;
    }
    const seq = this.loadSeq;
    const el = this.scroller()?.nativeElement;
    const previousHeight = el?.scrollHeight ?? 0;
    const previousTop = el?.scrollTop ?? 0;

    this.loadingOlder.set(true);
    this.api
      .getConversation(this.partner().userId, this.historyRequest(this.page + 1))
      .pipe(finalize(() => this.loadingOlder.set(false)))
      .subscribe({
        next: (result) => {
          if (seq !== this.loadSeq) {
            return;
          }
          this.page = result.currentPage;
          this.hasOlder.set(result.currentPage < result.totalPages);
          // A message that arrived live shifts the pages: repeated items are ignored by upsert, none is skipped.
          for (const message of result.items) {
            this.upsert(message);
          }
          // Keep what the user was looking at in place.
          setTimeout(() => {
            const scroller = this.scroller()?.nativeElement;
            if (scroller) {
              scroller.scrollTop = previousTop + (scroller.scrollHeight - previousHeight);
            }
          });
        },
        error: () => this.toaster.error(this.translate.instant('CHAT.ERROR_LOAD_MESSAGES')),
      });
  }

  private refreshNewest(): void {
    const seq = this.loadSeq;
    this.api.getConversation(this.partner().userId, this.historyRequest(1)).subscribe({
      next: (result) => {
        if (seq !== this.loadSeq) {
          return;
        }
        let added = false;
        for (const message of result.items) {
          added = this.upsert(message) || added;
          if (message.senderUserId === this.partner().userId && !message.isRead) {
            this.needsRead = true;
          }
        }
        if (added) {
          this.keepBottomOrChip(false);
        }
        this.markReadIfNeeded();
      },
      error: () => undefined,
    });
  }

  private historyRequest(page: number): GetConversationRequest {
    const request = new GetConversationRequest(); // newest first
    request.paging.page = page;
    request.paging.pageSize = CHAT_MESSAGES_PAGE_SIZE;
    return request;
  }

  // ---------------------------------------------------------------------------
  // Messages
  // ---------------------------------------------------------------------------

  /** The only way a message enters the list. Returns true when it was new. */
  private upsert(message: MessageDto): boolean {
    const list = this.messages();
    if (list.some((m) => m.id === message.id)) {
      return false;
    }
    // Ids grow with time, so this keeps oldest to newest.
    const next = [...list, message].sort((a, b) => a.id - b.id);
    this.messages.set(next);
    return true;
  }

  private belongsHere(message: MessageDto): boolean {
    const partnerId = this.partner().userId;
    const me = this.myUserId();
    return (
      (message.senderUserId === partnerId && message.receiverUserId === me) ||
      (message.senderUserId === me && message.receiverUserId === partnerId)
    );
  }

  private onHubMessage(message: MessageDto): void {
    if (!this.belongsHere(message)) {
      return;
    }
    const mine = message.senderUserId === this.myUserId();
    const wasNearBottom = this.isNearBottom();
    if (!this.upsert(message)) {
      return; // already shown (the REST answer came first)
    }
    if (!mine) {
      this.needsRead = true;
      this.markReadIfNeeded();
    }
    this.keepBottomOrChip(mine || wasNearBottom);
  }

  onSend(): void {
    if (this.content.invalid || this.sending()) {
      return;
    }
    const text = this.content.value.trim();
    this.sending.set(true);

    this.api
      .send({ receiverUserId: this.partner().userId, content: text })
      .pipe(finalize(() => this.sending.set(false)))
      .subscribe({
        next: (message) => {
          this.upsert(message); // the hub push of the same message (same id) changes nothing
          this.content.reset('');
          this.messageSent.emit(message);
          this.keepBottomOrChip(true);
          setTimeout(() => this.box()?.nativeElement.focus());
        },
        // The text stays in the box. A 409 (no open reservation) shows the backend text unchanged.
        error: (err) => this.toaster.error(extractApiErrorMessage(err) ?? this.translate.instant('CHAT.ERROR_SEND')),
      });
  }

  /** Enter sends, Shift+Enter is a new line. */
  onEnter(event: Event): void {
    const keyboard = event as KeyboardEvent;
    if (keyboard.shiftKey || keyboard.isComposing) {
      return;
    }
    keyboard.preventDefault();
    this.onSend();
  }

  // ---------------------------------------------------------------------------
  // Read state
  // ---------------------------------------------------------------------------

  private markReadIfNeeded(): void {
    if (!this.needsRead || this.markingRead || !isChatFocused()) {
      return;
    }
    const partnerId = this.partner().userId;
    this.needsRead = false;
    this.markingRead = true;

    this.api
      .markRead(partnerId)
      .pipe(
        finalize(() => {
          this.markingRead = false;
          // A message may have arrived while the request was running.
          if (this.needsRead) {
            this.markReadIfNeeded();
          }
        })
      )
      .subscribe({
        next: () => {
          this.readMarked.emit(partnerId);
          this.hub.refreshUnread();
        },
        error: () => (this.needsRead = true),
      });
  }

  // ---------------------------------------------------------------------------
  // Scrolling
  // ---------------------------------------------------------------------------

  isNearBottom(): boolean {
    const el = this.scroller()?.nativeElement;
    return !el || el.scrollHeight - el.scrollTop - el.clientHeight < CHAT_STICK_TO_BOTTOM_PX;
  }

  onScroll(): void {
    if (this.newMessageChip() && this.isNearBottom()) {
      this.newMessageChip.set(false);
    }
  }

  scrollToBottom(): void {
    this.newMessageChip.set(false);
    this.scrollToBottomSoon();
  }

  /** Follows the newest message when the user is at the bottom (or sent it), otherwise shows the "new message" chip. */
  private keepBottomOrChip(follow: boolean): void {
    if (follow) {
      this.scrollToBottomSoon();
    } else {
      this.newMessageChip.set(true);
    }
  }

  private scrollToBottomSoon(): void {
    setTimeout(() => {
      const el = this.scroller()?.nativeElement;
      if (el) {
        el.scrollTop = el.scrollHeight;
      }
    });
  }

  // ---------------------------------------------------------------------------
  // Template helpers
  // ---------------------------------------------------------------------------

  isMine(message: MessageDto): boolean {
    return message.senderUserId === this.myUserId();
  }

  isToday(day: Date): boolean {
    return isSameDay(day, new Date());
  }

  isYesterday(day: Date): boolean {
    return isSameDay(day, addDays(new Date(), -1));
  }
}
