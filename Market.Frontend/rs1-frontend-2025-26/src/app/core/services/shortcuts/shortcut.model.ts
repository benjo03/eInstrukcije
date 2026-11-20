/**
 * Keyboard shortcuts (D23): types, the action registry and the combination helpers.
 *
 * A combination is a string such as "Alt+KeyT" or "Alt+Shift+Digit1". The key part is
 * KeyboardEvent.code, so a binding does not depend on the keyboard layout. Only Alt or
 * Alt+Shift is allowed (Ctrl and Meta are rejected, so the browser's own shortcuts stay safe).
 */

export type ShortcutId =
  | 'theme'
  | 'help'
  | 'search'
  | 'home'
  | 'login'
  | 'logout'
  | 'tutorSearch'
  | 'tutors'
  | 'students'
  | 'subjects'
  | 'profile'
  | 'lessons'
  | 'adminLessons'
  | 'adminReservationPayments'
  | 'reservations'
  | 'payments'
  | 'earnings'
  | 'chat';

/** Who is logged in, used to decide which actions are offered. */
export interface ShortcutContext {
  isAuthenticated: boolean;
  isAdmin: boolean;
  isTutor: boolean;
  isStudent: boolean;
}

export interface ShortcutAction {
  id: ShortcutId;
  /** Translation key of the action name. */
  labelKey: string;
  /** Default combination. Defaults are unique across all roles. */
  defaultCombo: string;
  /** Whether the current user may use the action. Unavailable actions are not registered. */
  available: (ctx: ShortcutContext) => boolean;
}

/**
 * The registry. Later steps (lessons, reservations, payments, chat) only add entries here
 * and one case in ShortcutsService.run().
 */
export const SHORTCUT_ACTIONS: readonly ShortcutAction[] = [
  { id: 'theme', labelKey: 'SHORTCUTS.ACTIONS.THEME', defaultCombo: 'Alt+KeyT', available: () => true },
  { id: 'help', labelKey: 'SHORTCUTS.ACTIONS.HELP', defaultCombo: 'Alt+KeyK', available: () => true },
  { id: 'search', labelKey: 'SHORTCUTS.ACTIONS.SEARCH', defaultCombo: 'Alt+KeyS', available: () => true },
  { id: 'home', labelKey: 'SHORTCUTS.ACTIONS.HOME', defaultCombo: 'Alt+KeyH', available: () => true },
  { id: 'login', labelKey: 'SHORTCUTS.ACTIONS.LOGIN', defaultCombo: 'Alt+KeyL', available: (c) => !c.isAuthenticated },
  { id: 'logout', labelKey: 'SHORTCUTS.ACTIONS.LOGOUT', defaultCombo: 'Alt+KeyQ', available: (c) => c.isAuthenticated },
  { id: 'tutorSearch', labelKey: 'SHORTCUTS.ACTIONS.TUTOR_SEARCH', defaultCombo: 'Alt+KeyU', available: () => true },
  { id: 'tutors', labelKey: 'SHORTCUTS.ACTIONS.TUTORS', defaultCombo: 'Alt+Digit1', available: (c) => c.isAdmin },
  { id: 'students', labelKey: 'SHORTCUTS.ACTIONS.STUDENTS', defaultCombo: 'Alt+Digit2', available: (c) => c.isAdmin },
  { id: 'subjects', labelKey: 'SHORTCUTS.ACTIONS.SUBJECTS', defaultCombo: 'Alt+Digit3', available: (c) => c.isAdmin || c.isTutor },
  { id: 'profile', labelKey: 'SHORTCUTS.ACTIONS.PROFILE', defaultCombo: 'Alt+KeyP', available: (c) => !c.isAdmin && (c.isTutor || c.isStudent) },
  { id: 'lessons', labelKey: 'SHORTCUTS.ACTIONS.LESSONS', defaultCombo: 'Alt+KeyW', available: (c) => !c.isAdmin && (c.isTutor || c.isStudent) },
  { id: 'adminLessons', labelKey: 'SHORTCUTS.ACTIONS.ADMIN_LESSONS', defaultCombo: 'Alt+Digit4', available: (c) => c.isAdmin },
  { id: 'adminReservationPayments', labelKey: 'SHORTCUTS.ACTIONS.ADMIN_RESERVATION_PAYMENTS', defaultCombo: 'Alt+Digit5', available: (c) => c.isAdmin },
  { id: 'reservations', labelKey: 'SHORTCUTS.ACTIONS.RESERVATIONS', defaultCombo: 'Alt+KeyR', available: (c) => !c.isAdmin && (c.isTutor || c.isStudent) },
  { id: 'payments', labelKey: 'SHORTCUTS.ACTIONS.PAYMENTS', defaultCombo: 'Alt+Shift+KeyP', available: (c) => !c.isAdmin && c.isStudent },
  { id: 'earnings', labelKey: 'SHORTCUTS.ACTIONS.EARNINGS', defaultCombo: 'Alt+Shift+KeyE', available: (c) => !c.isAdmin && c.isTutor },
  { id: 'chat', labelKey: 'SHORTCUTS.ACTIONS.CHAT', defaultCombo: 'Alt+KeyC', available: (c) => !c.isAdmin && (c.isTutor || c.isStudent) },
];

/** Actions that still work while a dialog is open. All other actions navigate and are blocked. */
export const SHORTCUTS_ALLOWED_WITH_DIALOG: readonly ShortcutId[] = ['theme', 'help'];

// ---------------------------------------------------------------------------
// Combination helpers
// ---------------------------------------------------------------------------

const MODIFIER_CODES = new Set([
  'AltLeft', 'AltRight', 'ShiftLeft', 'ShiftRight', 'ControlLeft', 'ControlRight', 'MetaLeft', 'MetaRight',
  'OS', 'ContextMenu', 'CapsLock', 'NumLock', 'ScrollLock',
]);

const PUNCTUATION_CODES: Record<string, string> = {
  Slash: '/', Comma: ',', Period: '.', Minus: '-', Equal: '=', Semicolon: ';',
  Quote: "'", Backslash: '\\', BracketLeft: '[', BracketRight: ']', Backquote: '`',
};

/** Alt+<key> combinations the browser or the OS uses. They are never accepted. */
const BLOCKED_ALT = new Set([
  'ArrowLeft', 'ArrowRight', 'Home', 'F4', 'Tab', 'Space', 'Enter', 'Escape',
  'KeyD', // address bar
  'KeyE', // browser menu
  'KeyF', // browser menu
]);

/** Alt+Shift+<key> combinations used by the browser (focus toolbar, bookmarks bar, feedback, ...). */
const BLOCKED_ALT_SHIFT = new Set(['KeyT', 'KeyB', 'KeyA', 'KeyI']);

export type ComboError = 'NEEDS_ALT' | 'BLOCKED' | 'UNSUPPORTED_KEY';

export type ComboResult =
  | { kind: 'ignore' }                 // only a modifier key was pressed
  | { kind: 'error'; error: ComboError }
  | { kind: 'ok'; combo: string };

function isSupportedCode(code: string): boolean {
  return /^Key[A-Z]$/.test(code) || /^Digit[0-9]$/.test(code) || code in PUNCTUATION_CODES;
}

/** Checks a combination string (used for stored values too). */
export function validateCombo(combo: string): ComboError | null {
  const parts = combo.split('+');
  const code = parts[parts.length - 1];
  const modifiers = parts.slice(0, -1);
  const alt = modifiers.includes('Alt');
  const shift = modifiers.includes('Shift');
  const onlyAllowed = modifiers.every((m) => m === 'Alt' || m === 'Shift');

  if (!alt || !onlyAllowed || new Set(modifiers).size !== modifiers.length) {
    return 'NEEDS_ALT';
  }
  if (!isSupportedCode(code)) {
    return 'UNSUPPORTED_KEY';
  }
  if (shift ? BLOCKED_ALT_SHIFT.has(code) : BLOCKED_ALT.has(code)) {
    return 'BLOCKED';
  }
  return null;
}

/** Builds the combination of a keydown event. Used by the global listener and by the capture field. */
export function comboFromEvent(event: KeyboardEvent): ComboResult {
  if (MODIFIER_CODES.has(event.code)) {
    return { kind: 'ignore' };
  }
  if (!event.altKey || event.ctrlKey || event.metaKey) {
    return { kind: 'error', error: 'NEEDS_ALT' };
  }
  const combo = (event.shiftKey ? 'Alt+Shift+' : 'Alt+') + event.code;
  const error = validateCombo(combo);
  return error ? { kind: 'error', error } : { kind: 'ok', combo };
}

/** Parts for display, for example ["Alt", "Shift", "T"]. layout maps a code to the character on the user's keyboard. */
export function comboParts(combo: string, layout?: ReadonlyMap<string, string> | null): string[] {
  const parts = combo.split('+');
  const code = parts.pop() ?? '';
  const printed = layout?.get(code);
  let key: string;
  if (printed && printed.length === 1) {
    key = printed.toUpperCase();
  } else if (/^Key[A-Z]$/.test(code)) {
    key = code.slice(3);
  } else if (/^Digit[0-9]$/.test(code)) {
    key = code.slice(5);
  } else {
    key = PUNCTUATION_CODES[code] ?? code;
  }
  return [...parts, key];
}
