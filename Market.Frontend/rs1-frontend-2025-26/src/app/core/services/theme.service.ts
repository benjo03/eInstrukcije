import { Injectable, computed, signal } from '@angular/core';

export type AppTheme = 'light' | 'dark';

/**
 * Dark/light theme (D23).
 * - The theme is a class on <html> (theme-light / theme-dark). styles/_theme-tokens.scss reads it.
 * - The choice is saved in localStorage under one key. Without a saved choice the system
 *   preference (prefers-color-scheme) is used, and it is followed while the user has not chosen.
 * - index.html has a small script that sets the same class before the first paint (no flash).
 * - Other code (for example the keyboard shortcuts) switches the theme with toggle().
 */
@Injectable({ providedIn: 'root' })
export class ThemeService {
  static readonly STORAGE_KEY = 'theme';

  private readonly _theme = signal<AppTheme>(this.resolveInitialTheme());

  readonly theme = this._theme.asReadonly();
  readonly isDark = computed(() => this._theme() === 'dark');

  constructor() {
    this.applyToDocument(this._theme());

    // Follow the system theme until the user makes an explicit choice.
    this.systemQuery()?.addEventListener('change', (event) => {
      if (this.readStoredTheme() === null) {
        this.setTheme(event.matches ? 'dark' : 'light', false);
      }
    });
  }

  toggle(): void {
    this.setTheme(this._theme() === 'dark' ? 'light' : 'dark');
  }

  setTheme(theme: AppTheme, persist = true): void {
    this._theme.set(theme);
    this.applyToDocument(theme);
    if (persist) {
      try {
        localStorage.setItem(ThemeService.STORAGE_KEY, theme);
      } catch {
        // Storage blocked: the theme still works for this session.
      }
    }
  }

  private resolveInitialTheme(): AppTheme {
    const stored = this.readStoredTheme();
    if (stored) {
      return stored;
    }
    return this.systemQuery()?.matches ? 'dark' : 'light';
  }

  private readStoredTheme(): AppTheme | null {
    try {
      const value = localStorage.getItem(ThemeService.STORAGE_KEY);
      return value === 'light' || value === 'dark' ? value : null;
    } catch {
      return null;
    }
  }

  private systemQuery(): MediaQueryList | null {
    return typeof window !== 'undefined' && typeof window.matchMedia === 'function'
      ? window.matchMedia('(prefers-color-scheme: dark)')
      : null;
  }

  private applyToDocument(theme: AppTheme): void {
    const root = document.documentElement;
    root.classList.remove('theme-light', 'theme-dark');
    root.classList.add(theme === 'dark' ? 'theme-dark' : 'theme-light');
  }
}
