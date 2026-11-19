import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

/**
 * One language menu for the public header (same behaviour as the copies in the admin, tutor and student layouts):
 * bs / en, stored in localStorage under the key 'language'.
 */
@Component({
  selector: 'app-language-switch',
  standalone: false,
  templateUrl: './language-switch.component.html',
  styleUrl: './language-switch.component.scss',
})
export class LanguageSwitchComponent {
  private readonly translate = inject(TranslateService);

  readonly languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' },
  ];

  get currentLang(): string {
    return this.translate.currentLang || 'bs';
  }

  get current() {
    return this.languages.find(l => l.code === this.currentLang) ?? this.languages[0];
  }

  switchLanguage(code: string): void {
    this.translate.use(code);
    try {
      localStorage.setItem('language', code);
    } catch {
      // storage can be blocked; the language still changes for this session
    }
  }
}
