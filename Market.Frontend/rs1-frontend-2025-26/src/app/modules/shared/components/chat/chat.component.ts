import { Component, inject, OnInit, signal, viewChild } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ChatHubService } from '../../../../core/services/chat-hub.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { MessagesApiService } from '../../../../api-services/messages/messages-api.service';
import { ContactDto, ConversationDto, ListContactsRequest, MessageDto } from '../../../../api-services/messages/messages-api.model';
import { ChatPartner } from './chat-partner.model';
import { ChatConversationListComponent } from './chat-conversation-list/chat-conversation-list.component';
import { ChatNewConversationDialogComponent } from './chat-new-conversation-dialog/chat-new-conversation-dialog.component';

/** The query parameter the "Message" buttons use: /student/chat?userId=12. The id is a USER id. */
export const CHAT_USER_QUERY_PARAM = 'userId';

/**
 * Chat of a tutor or a student (one to one). Left: my conversations. Right: the open conversation.
 * Used by both roles through the routes /student/chat and /tutor/chat.
 */
@Component({
  selector: 'app-chat',
  standalone: false,
  templateUrl: './chat.component.html',
  styleUrl: './chat.component.scss',
})
export class ChatComponent implements OnInit {
  private readonly dialog = inject(MatDialog);
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(MessagesApiService);
  private readonly toaster = inject(ToasterService);
  private readonly translate = inject(TranslateService);
  readonly hub = inject(ChatHubService);

  readonly partner = signal<ChatPartner | null>(null);
  private readonly list = viewChild(ChatConversationListComponent);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.queryParamMap.get(CHAT_USER_QUERY_PARAM));
    if (Number.isInteger(id) && id > 0) {
      this.openFromLink(id);
    }
  }

  onSelect(conversation: ConversationDto): void {
    this.partner.set({
      userId: conversation.userId,
      fullName: conversation.fullName,
      profileImageUrl: conversation.profileImageUrl,
      role: conversation.role,
      unreadCount: conversation.unreadCount,
    });
  }

  onNewConversation(): void {
    this.dialog
      .open<ChatNewConversationDialogComponent, void, ContactDto>(ChatNewConversationDialogComponent, {
        width: '480px',
        maxWidth: '95vw',
        autoFocus: false,
      })
      .afterClosed()
      .subscribe((contact) => {
        if (contact) {
          this.partner.set({ ...contact, unreadCount: 0 });
        }
      });
  }

  onBack(): void {
    this.partner.set(null);
  }

  /** The thread sent a message: the list row is updated at once (the hub push of the same message changes nothing). */
  onMessageSent(message: MessageDto): void {
    this.list()?.applyMessage(message);
  }

  /** The thread marked the conversation as read: the row badge goes to 0. */
  onReadMarked(userId: number): void {
    this.list()?.clearUnread(userId);
  }

  /** Opens the person from a "Message" button. Only people I may message now are in the contacts, so that is the lookup. */
  private openFromLink(userId: number): void {
    const request = new ListContactsRequest();
    request.paging.pageSize = 100;
    this.api.listContacts(request).subscribe({
      next: (result) => {
        const contact = result.items.find((c) => c.userId === userId);
        if (contact) {
          this.partner.set({ ...contact, unreadCount: 0 });
        } else {
          this.toaster.info(this.translate.instant('CHAT.NOT_A_CONTACT'));
        }
      },
      error: () => this.toaster.error(this.translate.instant('CHAT.ERROR_CONTACTS')),
    });
  }
}
