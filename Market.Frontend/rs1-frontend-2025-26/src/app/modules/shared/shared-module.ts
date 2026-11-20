import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {FitPaginatorBarComponent} from './components/fit-paginator-bar/fit-paginator-bar.component';
import {materialModules} from './material-modules';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {TranslatePipe} from '@ngx-translate/core';
import { FitConfirmDialogComponent } from './components/fit-confirm-dialog/fit-confirm-dialog.component';
import {DialogHelperService} from './services/dialog-helper.service';
import { FitLoadingBarComponent } from './components/fit-loading-bar/fit-loading-bar.component';
import { FitTableSkeletonComponent } from './components/fit-table-skeleton/fit-table-skeleton.component';
import { FitImageUploadComponent } from './components/fit-image-upload/fit-image-upload.component';
import { ApiUrlPipe } from './pipes/api-url.pipe';
import { ThemeToggleComponent } from './components/theme-toggle/theme-toggle.component';
import { ShortcutsButtonComponent } from './components/shortcuts-button/shortcuts-button.component';
import { ShortcutsSettingsDialogComponent } from './components/shortcuts-settings-dialog/shortcuts-settings-dialog.component';
import { ShortcutsHelpDialogComponent } from './components/shortcuts-help-dialog/shortcuts-help-dialog.component';

import { LanguageSwitchComponent } from './components/language-switch/language-switch.component';
import { WeekScheduleComponent } from './components/week-schedule/week-schedule.component';
import { ReservationStatusBadgeComponent } from './components/reservation-status-badge/reservation-status-badge.component';
import { PaymentStatusBadgeComponent } from './components/payment-status-badge/payment-status-badge.component';
import { BookLessonDialogComponent } from './components/book-lesson-dialog/book-lesson-dialog.component';
import { ChatComponent } from './components/chat/chat.component';
import { ChatConversationListComponent } from './components/chat/chat-conversation-list/chat-conversation-list.component';
import { ChatThreadComponent } from './components/chat/chat-thread/chat-thread.component';
import { ChatNewConversationDialogComponent } from './components/chat/chat-new-conversation-dialog/chat-new-conversation-dialog.component';

@NgModule({
  declarations: [
    FitPaginatorBarComponent,
    FitConfirmDialogComponent,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitImageUploadComponent,
    ThemeToggleComponent,
    LanguageSwitchComponent,
    ShortcutsButtonComponent,
    ShortcutsSettingsDialogComponent,
    ShortcutsHelpDialogComponent,
    WeekScheduleComponent,
    BookLessonDialogComponent,
    ReservationStatusBadgeComponent,
    PaymentStatusBadgeComponent,
    ChatComponent,
    ChatConversationListComponent,
    ChatThreadComponent,
    ChatNewConversationDialogComponent,
    ApiUrlPipe
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    TranslatePipe,
    ...materialModules
  ],
  providers: [
    DialogHelperService
  ],
  exports:[
    FitPaginatorBarComponent,
    CommonModule,
    ReactiveFormsModule,
    TranslatePipe,
    FormsModule,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitImageUploadComponent,
    ThemeToggleComponent,
    LanguageSwitchComponent,
    ShortcutsButtonComponent,
    WeekScheduleComponent,
    BookLessonDialogComponent,
    ReservationStatusBadgeComponent,
    PaymentStatusBadgeComponent,
    ChatComponent,
    ApiUrlPipe,
    materialModules
  ]
})
export class SharedModule { }
