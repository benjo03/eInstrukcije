import { computed, effect, inject, Injectable, signal, untracked } from '@angular/core';
import { HubConnection, HubConnectionBuilder, LogLevel } from '@microsoft/signalr';
import { jwtDecode } from 'jwt-decode';
import { catchError, debounceTime, EMPTY, firstValueFrom, Subject, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MessagesApiService } from '../../api-services/messages/messages-api.service';
import { MessageDto, MessagesReadEvent, UnreadCountDto } from '../../api-services/messages/messages-api.model';
import { AuthFacadeService } from './auth/auth-facade.service';

export type ChatConnectionState = 'disconnected' | 'connecting' | 'connected' | 'reconnecting';

/** Seconds before the expiry at which the access token is renewed before the hub asks for it. */
const TOKEN_REFRESH_MARGIN_SECONDS = 30;
/** Pause between my own start attempts after SignalR's automatic reconnect gave up. */
const RESTART_DELAY_MS = 30_000;
const UNREAD_REFRESH_DEBOUNCE_MS = 250;

/**
 * The SignalR connection of the chat (`/hubs/chat`). It is a thin push channel: sending is REST (MessagesApiService).
 * - Starts when a tutor or a student is logged in, stops on logout (the admin has no chat).
 * - Exposes the two server events, a "reconnected" event and the unread counters.
 * - The token is never logged by this code. Identity everywhere is the USER id (JWT "sub").
 */
@Injectable({ providedIn: 'root' })
export class ChatHubService {
  private readonly auth = inject(AuthFacadeService);
  private readonly api = inject(MessagesApiService);

  /** A message was sent to me or by me (also from my other tabs). Same shape as the REST message. */
  readonly messageReceived$ = new Subject<MessageDto>();
  /** Somebody marked a conversation as read (both users of the conversation get this). */
  readonly messagesRead$ = new Subject<MessagesReadEvent>();
  /** The hub is connected again after an outage: refetch what may have been missed. */
  readonly reconnected$ = new Subject<void>();

  readonly connectionState = signal<ChatConnectionState>('disconnected');
  /** Unread messages sent to me, for the menu badge. */
  readonly unreadTotal = signal(0);
  readonly unreadConversations = signal(0);

  /** The user id when a tutor or a student is logged in, otherwise null. A number, so a token refresh does not restart the hub. */
  private readonly chatUserId = computed<number | null>(() => {
    const user = this.auth.currentUser();
    return user && !user.isAdmin && (user.isTutor || user.isStudent) ? user.userId : null;
  });

  private connection: HubConnection | null = null;
  private activeUserId: number | null = null;
  private generation = 0;
  private restartTimer: ReturnType<typeof setTimeout> | null = null;
  private hasBeenConnected = false;
  private readonly unreadRefresh$ = new Subject<void>();

  constructor() {
    effect(() => {
      const userId = this.chatUserId();
      untracked(() => this.apply(userId));
    });

    // One request after a short pause, however many events arrive in a burst.
    this.unreadRefresh$
      .pipe(
        debounceTime(UNREAD_REFRESH_DEBOUNCE_MS),
        switchMap(() => this.api.getUnreadCount().pipe(catchError(() => EMPTY)))
      )
      .subscribe((count) => this.setUnread(count));

    this.messageReceived$.subscribe((message) => {
      if (message.senderUserId !== this.chatUserId()) {
        this.refreshUnread();
      }
    });
    this.messagesRead$.subscribe((event) => {
      if (event.readerUserId === this.chatUserId()) {
        this.refreshUnread();
      }
    });
  }

  /** Reads the unread counters again from the server. */
  refreshUnread(): void {
    this.unreadRefresh$.next();
  }

  // ---------------------------------------------------------------------------
  // Lifecycle
  // ---------------------------------------------------------------------------

  private apply(userId: number | null): void {
    if (userId === this.activeUserId) {
      return;
    }
    this.activeUserId = userId;
    this.generation++;
    this.clearRestartTimer();
    this.hasBeenConnected = false;

    const old = this.connection;
    this.connection = null;
    if (old) {
      void old.stop().catch(() => undefined);
    }

    this.unreadTotal.set(0);
    this.unreadConversations.set(0);

    if (userId === null) {
      this.connectionState.set('disconnected');
      return;
    }

    this.connection = this.build(this.generation);
    void this.startConnection(this.connection, this.generation);
  }

  private build(generation: number): HubConnection {
    const connection = new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`, { accessTokenFactory: () => this.freshAccessToken() })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('ReceiveMessage', (message: MessageDto) => this.messageReceived$.next(message));
    connection.on('MessagesRead', (event: MessagesReadEvent) => this.messagesRead$.next(event));

    connection.onreconnecting(() => {
      if (generation === this.generation) {
        this.connectionState.set('reconnecting');
      }
    });
    connection.onreconnected(() => {
      if (generation === this.generation) {
        this.onConnected();
      }
    });
    connection.onclose(() => {
      if (generation !== this.generation) {
        return;
      }
      // The automatic retries are used up: keep trying every 30 s while the user stays logged in.
      this.connectionState.set('reconnecting');
      this.scheduleRestart(connection, generation);
    });

    return connection;
  }

  private async startConnection(connection: HubConnection, generation: number): Promise<void> {
    if (generation !== this.generation) {
      return;
    }
    if (this.connectionState() !== 'reconnecting') {
      this.connectionState.set('connecting');
    }
    try {
      await connection.start();
    } catch {
      if (generation === this.generation) {
        this.connectionState.set('reconnecting');
        this.scheduleRestart(connection, generation);
      }
      return;
    }
    if (generation !== this.generation) {
      void connection.stop().catch(() => undefined);
      return;
    }
    this.onConnected();
  }

  private onConnected(): void {
    this.connectionState.set('connected');
    // The first connect only loads the counters; after an outage the screens also refetch (reconnected$).
    if (this.hasBeenConnected) {
      this.reconnected$.next();
    }
    this.hasBeenConnected = true;
    this.refreshUnread();
  }

  private scheduleRestart(connection: HubConnection, generation: number): void {
    this.clearRestartTimer();
    this.restartTimer = setTimeout(() => void this.startConnection(connection, generation), RESTART_DELAY_MS);
  }

  private clearRestartTimer(): void {
    if (this.restartTimer !== null) {
      clearTimeout(this.restartTimer);
      this.restartTimer = null;
    }
  }

  private setUnread(count: UnreadCountDto): void {
    this.unreadTotal.set(count.total);
    this.unreadConversations.set(count.conversations);
  }

  // ---------------------------------------------------------------------------
  // Token
  // ---------------------------------------------------------------------------

  /**
   * Called by SignalR on every negotiate, also on every reconnect. An idle tab makes no HTTP call, so its access token
   * can be expired by then. In that case one cheap authenticated request goes through HttpClient: the interceptor
   * refreshes the token (its one shared refresh), and the new token is read from storage. The auth code is not touched.
   */
  private async freshAccessToken(): Promise<string> {
    let token = this.auth.getAccessToken();
    if (token && this.isExpiring(token)) {
      try {
        this.setUnread(await firstValueFrom(this.api.getUnreadCount()));
      } catch {
        // The interceptor ends the session when the refresh token is rejected; otherwise SignalR retries.
      }
      token = this.auth.getAccessToken();
    }
    return token ?? '';
  }

  private isExpiring(token: string): boolean {
    try {
      const { exp } = jwtDecode<{ exp?: number }>(token);
      return !exp || exp * 1000 - Date.now() < TOKEN_REFRESH_MARGIN_SECONDS * 1000;
    } catch {
      return true;
    }
  }
}
