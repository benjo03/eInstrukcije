import { Component, DestroyRef, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { catchError, debounceTime, distinctUntilChanged, finalize, map, of, startWith, switchMap, tap } from 'rxjs';
import { MessagesApiService } from '../../../../../api-services/messages/messages-api.service';
import { ContactDto, ListContactsRequest, ListContactsResponse } from '../../../../../api-services/messages/messages-api.model';
import { CHAT_CONTACTS_PAGE_SIZE, CHAT_SEARCH_DEBOUNCE_MS } from '../../../../../core/constants/chat-constants';

/**
 * "New conversation": the people I may message now (GET Messages/contacts: an open reservation between us).
 * Live search and "load more" paging, both in the backend. Closes with the chosen ContactDto.
 */
@Component({
  selector: 'app-chat-new-conversation-dialog',
  standalone: false,
  templateUrl: './chat-new-conversation-dialog.component.html',
  styleUrl: './chat-new-conversation-dialog.component.scss',
})
export class ChatNewConversationDialogComponent implements OnInit {
  private readonly api = inject(MessagesApiService);
  private readonly dialogRef = inject(MatDialogRef<ChatNewConversationDialogComponent, ContactDto>);
  private readonly destroyRef = inject(DestroyRef);

  readonly search = new FormControl('', { nonNullable: true });
  readonly contacts = signal<ContactDto[]>([]);
  readonly loading = signal(false);
  readonly loadingMore = signal(false);
  readonly error = signal(false);
  readonly hasMore = signal(false);
  readonly hasFilter = signal(false);

  private page = 1;

  ngOnInit(): void {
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
      .subscribe((result) => {
        if (result) {
          this.page = result.currentPage;
          this.hasMore.set(result.currentPage < result.totalPages);
          this.contacts.set(result.items);
        }
      });
  }

  loadMore(): void {
    if (this.loadingMore() || !this.hasMore()) {
      return;
    }
    this.loadingMore.set(true);
    this.fetch(this.page + 1)
      .pipe(finalize(() => this.loadingMore.set(false)))
      .subscribe((result) => {
        if (result) {
          this.page = result.currentPage;
          this.hasMore.set(result.currentPage < result.totalPages);
          this.contacts.update((rows) => [...rows, ...result.items]);
        }
      });
  }

  choose(contact: ContactDto): void {
    this.dialogRef.close(contact);
  }

  close(): void {
    this.dialogRef.close();
  }

  private fetch(page: number) {
    const request = new ListContactsRequest();
    request.paging.page = page;
    request.paging.pageSize = CHAT_CONTACTS_PAGE_SIZE;
    request.search = this.search.value.trim() || null;

    if (page === 1) {
      this.loading.set(true);
      this.error.set(false);
    }
    return this.api.listContacts(request).pipe(
      catchError(() => {
        this.error.set(true);
        return of<ListContactsResponse | null>(null);
      }),
      finalize(() => {
        if (page === 1) {
          this.loading.set(false);
        }
      })
    );
  }
}
