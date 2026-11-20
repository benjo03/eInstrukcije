import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ChatHubService } from '../../../core/services/chat-hub.service';
import { TutorAccountService } from '../services/tutor-account.service';

@Component({
  selector: 'app-tutor-layout',
  standalone: false,
  templateUrl: './tutor-layout.component.html',
  styleUrl: './tutor-layout.component.scss',
})
export class TutorLayoutComponent implements OnInit, OnDestroy {
  private translate = inject(TranslateService);
  /** Unread messages badge in the menu (live from the chat hub). */
  chatHub = inject(ChatHubService);
  account = inject(TutorAccountService);

  currentLang: string = this.translate.currentLang || 'bs';

  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' },
  ];

  ngOnInit(): void {
    this.account.load();
  }

  ngOnDestroy(): void {
    // The next login must not briefly show the previous tutor.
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
