import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';
import { ThemeService } from './core/services/theme.service';
import { ChatHubService } from './core/services/chat-hub.service';
import { ShortcutsService } from './core/services/shortcuts/shortcuts.service';
import { ShortcutsHelpDialogComponent } from './modules/shared/components/shortcuts-help-dialog/shortcuts-help-dialog.component';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit, OnDestroy {
  protected readonly title = signal('rs1-frontend-2025-26');
  currentLang: string = 'bs';

  private readonly shortcuts = inject(ShortcutsService);
  private readonly dialog = inject(MatDialog);
  // Injected so the chat connection starts and stops with the login (a tutor or a student; no chat for the admin).
  private readonly chatHub = inject(ChatHubService);
  private helpDialog: MatDialogRef<ShortcutsHelpDialogComponent> | null = null;
  private helpSubscription?: Subscription;

  // ThemeService is injected so the saved theme is applied as soon as the app starts (D23).
  constructor(private translate: TranslateService, private theme: ThemeService) {
    // Inicijalizacija translate servisa
    this.translate.addLangs(['en', 'bs']);
    this.translate.setDefaultLang('bs');

    // Učitaj jezik iz localStorage ili koristi default
    const savedLang = localStorage.getItem('language') || 'bs';
    this.currentLang = savedLang;

    this.translate.use(savedLang).subscribe({
      error: (error) => {
        console.error('Error loading translations:', error);
        console.error('Check if files exist at: /i18n/' + savedLang + '.json');
      }
    });
  }

  ngOnInit(): void {
    // Customizable keyboard shortcuts (D23): one global listener; the help key opens or closes the help dialog.
    this.shortcuts.init();
    this.helpSubscription = this.shortcuts.helpRequested.subscribe(() => this.toggleHelpDialog());
  }

  ngOnDestroy(): void {
    this.helpSubscription?.unsubscribe();
    this.shortcuts.destroy();
  }

  private toggleHelpDialog(): void {
    if (this.helpDialog) {
      this.helpDialog.close();
      return;
    }
    this.helpDialog = this.dialog.open(ShortcutsHelpDialogComponent, { autoFocus: false });
    this.helpDialog.afterClosed().subscribe(() => (this.helpDialog = null));
  }

  switchLanguage(lang: string): void {
    this.currentLang = lang;
    localStorage.setItem('language', lang);
    this.translate.use(lang).subscribe({
      error: (error) => {
        console.error('Error switching language:', error);
      }
    });
  }
}
