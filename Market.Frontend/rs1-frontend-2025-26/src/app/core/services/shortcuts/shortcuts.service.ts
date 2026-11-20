import { Injectable, NgZone, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { Subject } from 'rxjs';

import { AuthFacadeService } from '../auth/auth-facade.service';
import { ThemeService } from '../theme.service';
import { ToasterService } from '../toaster.service';
import {
  SHORTCUT_ACTIONS,
  SHORTCUTS_ALLOWED_WITH_DIALOG,
  ShortcutAction,
  ShortcutContext,
  ShortcutId,
  comboFromEvent,
  comboParts,
  validateCombo,
} from './shortcut.model';

export type RebindResult =
  | { ok: true }
  | { ok: false; reason: 'CONFLICT'; conflictWith: ShortcutAction };

/**
 * Customizable keyboard shortcuts (D23).
 * - A registry of actions (shortcut.model.ts), each with a default combination.
 * - The user's changes are saved in localStorage under one key. Only the differences from the
 *   defaults are saved, so a changed default still reaches users who never customized.
 * - One global keydown listener reads the current bindings on every key press, so a new binding
 *   works immediately.
 * - Only actions the current role may use are active (the route guards still apply on top).
 */
@Injectable({ providedIn: 'root' })
export class ShortcutsService {
  static readonly STORAGE_KEY = 'shortcuts';
  private static readonly STORAGE_VERSION = 1;

  private readonly auth = inject(AuthFacadeService);
  private readonly router = inject(Router);
  private readonly theme = inject(ThemeService);
  private readonly dialog = inject(MatDialog);
  private readonly toaster = inject(ToasterService);
  private readonly translate = inject(TranslateService);
  private readonly zone = inject(NgZone);

  /** Saved differences from the defaults: action id -> combination. */
  private readonly overrides = signal<Record<string, string>>(this.readStored());

  /** Character printed on the user's keyboard for each physical key (Chromium only, used for labels). */
  private readonly layout = signal<ReadonlyMap<string, string> | null>(null);

  /** True while the settings dialog records a new combination: the global listener is paused. */
  readonly capturing = signal(false);

  /** The AppComponent opens (or closes) the help dialog when this emits. */
  readonly helpRequested = new Subject<void>();

  private readonly context = computed<ShortcutContext>(() => ({
    isAuthenticated: this.auth.isAuthenticated(),
    isAdmin: this.auth.isAdmin(),
    isTutor: this.auth.isTutor(),
    isStudent: this.auth.isStudent(),
  }));

  /** Actions the current user may use, in registry order. */
  readonly actions = computed(() => SHORTCUT_ACTIONS.filter((a) => a.available(this.context())));

  /** True when at least one action differs from its default. */
  readonly hasCustomBindings = computed(() => Object.keys(this.overrides()).length > 0);

  private started = false;
  private readonly onKeyDown = (event: KeyboardEvent) => this.handleKeyDown(event);

  // ---------------------------------------------------------------------------
  // Lifecycle
  // ---------------------------------------------------------------------------

  /** Called once by AppComponent. */
  init(): void {
    if (this.started) {
      return;
    }
    this.started = true;
    // Capture phase on window, so the combination is seen before Angular Material or the browser's page handlers.
    this.zone.runOutsideAngular(() => window.addEventListener('keydown', this.onKeyDown, { capture: true }));

    const keyboard = (navigator as unknown as { keyboard?: { getLayoutMap?: () => Promise<ReadonlyMap<string, string>> } }).keyboard;
    keyboard?.getLayoutMap?.().then((map) => this.layout.set(map)).catch(() => undefined);
  }

  destroy(): void {
    window.removeEventListener('keydown', this.onKeyDown, { capture: true });
    this.started = false;
  }

  // ---------------------------------------------------------------------------
  // Bindings
  // ---------------------------------------------------------------------------

  /** Current combination of an action (the saved one, otherwise the default). */
  bindingOf(id: ShortcutId): string {
    return this.overrides()[id] ?? this.definition(id).defaultCombo;
  }

  defaultOf(id: ShortcutId): string {
    return this.definition(id).defaultCombo;
  }

  isCustomized(id: ShortcutId): boolean {
    return id in this.overrides();
  }

  /** Display parts of the current combination, for example ["Alt", "T"]. */
  partsOf(id: ShortcutId): string[] {
    return comboParts(this.bindingOf(id), this.layout());
  }

  defaultPartsOf(id: ShortcutId): string[] {
    return comboParts(this.defaultOf(id), this.layout());
  }

  /**
   * Assigns a new combination. A combination cannot belong to two actions: if another action
   * (of any role, so a user with several roles can never get a clash) already uses it, nothing is saved.
   */
  rebind(id: ShortcutId, combo: string): RebindResult {
    const conflictWith = SHORTCUT_ACTIONS.find((a) => a.id !== id && this.bindingOf(a.id) === combo);
    if (conflictWith) {
      return { ok: false, reason: 'CONFLICT', conflictWith };
    }
    const next = { ...this.overrides() };
    if (combo === this.defaultOf(id)) {
      delete next[id];
    } else {
      next[id] = combo;
    }
    this.commit(next);
    return { ok: true };
  }

  reset(id: ShortcutId): void {
    const next = { ...this.overrides() };
    delete next[id];
    // Another action may have been moved onto this default meanwhile: it gets its own default back.
    this.commit(this.removeDuplicates(next));
  }

  resetAll(): void {
    this.commit({});
  }

  // ---------------------------------------------------------------------------
  // Global listener
  // ---------------------------------------------------------------------------

  private handleKeyDown(event: KeyboardEvent): void {
    if (this.capturing()) {
      return;
    }

    const target = event.target as HTMLElement | null;
    if (target && this.isTypingElement(target) && !(event.altKey || event.ctrlKey)) {
      return; // plain keys never trigger anything while typing (every binding needs Alt anyway)
    }

    const result = comboFromEvent(event);
    if (result.kind !== 'ok') {
      return;
    }

    const action = this.actions().find((a) => this.bindingOf(a.id) === result.combo);
    if (!action) {
      return;
    }

    // Matched: stop the browser's own Alt menus and shortcuts, also on key repeat.
    event.preventDefault();
    if (event.repeat) {
      return;
    }

    // Navigation is blocked while a dialog is open; only the theme and the help key still work.
    if (this.dialog.openDialogs.length > 0 && !SHORTCUTS_ALLOWED_WITH_DIALOG.includes(action.id)) {
      return;
    }

    this.zone.run(() => this.run(action.id));
  }

  private run(id: ShortcutId): void {
    const ctx = this.context();
    switch (id) {
      case 'theme':
        this.theme.toggle();
        break;
      case 'help':
        this.helpRequested.next();
        break;
      case 'search':
        this.focusSearch();
        break;
      case 'home':
        this.go(ctx.isAdmin ? '/admin/subjects' : ctx.isTutor ? '/tutor' : ctx.isStudent ? '/student' : '/');
        break;
      case 'login':
        this.go('/auth/login');
        break;
      case 'logout':
        this.go('/auth/logout');
        break;
      case 'tutorSearch':
        this.go('/tutor-search');
        break;
      case 'tutors':
        if (ctx.isAdmin) this.go('/admin/tutors');
        break;
      case 'students':
        if (ctx.isAdmin) this.go('/admin/students');
        break;
      case 'subjects':
        if (ctx.isAdmin) this.go('/admin/subjects');
        else if (ctx.isTutor) this.go('/tutor/subjects');
        break;
      case 'profile':
        if (ctx.isTutor) this.go('/tutor/profile');
        else if (ctx.isStudent) this.go('/student/profile');
        break;
      case 'lessons':
        // One action for both roles (Alt+W): the tutor's schedule or the student's lessons.
        if (ctx.isTutor) this.go('/tutor/schedule');
        else if (ctx.isStudent) this.go('/student/lessons');
        break;
      case 'adminLessons':
        if (ctx.isAdmin) this.go('/admin/lessons');
        break;
      case 'adminReservationPayments':
        if (ctx.isAdmin) this.go('/admin/reservation-payments');
        break;
      case 'reservations':
        // One action for both roles (Alt+R), like Alt+W: the tutor's requests or the student's reservations.
        if (ctx.isTutor) this.go('/tutor/reservations');
        else if (ctx.isStudent) this.go('/student/reservations');
        break;
      case 'payments':
        if (ctx.isStudent) this.go('/student/payments');
        break;
      case 'earnings':
        if (ctx.isTutor) this.go('/tutor/earnings');
        break;
      case 'chat':
        if (ctx.isTutor) this.go('/tutor/chat');
        else if (ctx.isStudent) this.go('/student/chat');
        break;
    }
  }

  private go(url: string): void {
    void this.router.navigateByUrl(url);
  }

  /** Focuses the first visible filter field of the list screen (inputs marked data-shortcut="search"). */
  private focusSearch(): void {
    const inputs = Array.from(document.querySelectorAll<HTMLInputElement>('input[data-shortcut="search"]'));
    const input = inputs.find((el) => el.offsetParent !== null);
    if (input) {
      input.focus();
      input.select();
    } else {
      this.toaster.info(this.translate.instant('SHORTCUTS.NO_SEARCH_ON_PAGE'));
    }
  }

  private isTypingElement(el: HTMLElement): boolean {
    const tag = el.tagName.toLowerCase();
    return tag === 'input' || tag === 'textarea' || tag === 'select' || el.isContentEditable;
  }

  // ---------------------------------------------------------------------------
  // Storage
  // ---------------------------------------------------------------------------

  private definition(id: ShortcutId): ShortcutAction {
    return SHORTCUT_ACTIONS.find((a) => a.id === id)!;
  }

  private commit(next: Record<string, string>): void {
    this.overrides.set(next);
    try {
      if (Object.keys(next).length === 0) {
        localStorage.removeItem(ShortcutsService.STORAGE_KEY);
      } else {
        localStorage.setItem(
          ShortcutsService.STORAGE_KEY,
          JSON.stringify({ version: ShortcutsService.STORAGE_VERSION, bindings: next })
        );
      }
    } catch {
      // Storage blocked: the bindings still work for this session.
    }
  }

  /** Reads the saved bindings and drops anything invalid (unknown action, bad or blocked combination, duplicate). */
  private readStored(): Record<string, string> {
    try {
      const raw = localStorage.getItem(ShortcutsService.STORAGE_KEY);
      if (!raw) {
        return {};
      }
      const parsed = JSON.parse(raw);
      if (parsed?.version !== ShortcutsService.STORAGE_VERSION || typeof parsed.bindings !== 'object' || !parsed.bindings) {
        return {};
      }

      const clean: Record<string, string> = {};
      for (const action of SHORTCUT_ACTIONS) {
        const combo = parsed.bindings[action.id];
        if (typeof combo === 'string' && combo !== action.defaultCombo && validateCombo(combo) === null) {
          clean[action.id] = combo;
        }
      }
      return this.removeDuplicates(clean);
    } catch {
      return {};
    }
  }

  /** While two actions share an effective combination, both lose their saved override (defaults are unique). */
  private removeDuplicates(overrides: Record<string, string>): Record<string, string> {
    const result = { ...overrides };
    let changed = true;
    while (changed) {
      changed = false;
      const seen = new Map<string, ShortcutId>();
      for (const action of SHORTCUT_ACTIONS) {
        const effective = result[action.id] ?? action.defaultCombo;
        const other = seen.get(effective);
        if (other) {
          delete result[action.id];
          delete result[other];
          changed = true;
          break;
        }
        seen.set(effective, action.id);
      }
    }
    return result;
  }
}
