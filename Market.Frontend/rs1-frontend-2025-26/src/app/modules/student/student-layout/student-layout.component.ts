import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ChatHubService } from '../../../core/services/chat-hub.service';
import { StudentAccountService } from '../services/student-account.service';

@Component({
  selector: 'app-student-layout',
  standalone: false,
  templateUrl: './student-layout.component.html',
  styleUrl: './student-layout.component.scss',
})
export class StudentLayoutComponent implements OnInit, OnDestroy {
  private translate = inject(TranslateService);
  /** Unread messages badge in the menu (live from the chat hub). */
  chatHub = inject(ChatHubService);
  account = inject(StudentAccountService);

  currentLang: string = this.translate.currentLang || 'bs';

  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' },
  ];

  ngOnInit(): void {
    this.account.load();
  }

  ngOnDestroy(): void {
    // The next login must not briefly show the previous student.
    this.account.clear();
  }

  switchLanguage(langCode: string): void {
    this.currentLang = langCode;
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }

  getCurrentLanguage() {
    return this.languages.find((lang) => lang.code === this.currentLang);
  }
}
