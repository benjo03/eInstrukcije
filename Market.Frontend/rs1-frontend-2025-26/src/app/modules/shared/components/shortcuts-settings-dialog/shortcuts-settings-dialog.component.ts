import { Component, ElementRef, OnDestroy, ViewChild, inject, signal } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';

import { ShortcutsService } from '../../../../core/services/shortcuts/shortcuts.service';
import { ShortcutAction, ShortcutId, comboFromEvent } from '../../../../core/services/shortcuts/shortcut.model';

interface CaptureError {
  /** Translation key of the message. */
  key: string;
  /** Translation key of the action that already uses the combination (conflict only). */
  conflictLabelKey?: string;
}

/**
 * Settings dialog (D23): every action with its current key and its default, rebind by pressing
 * the new combination, reset one action or all of them. Changes are saved and active at once.
 */
@Component({
  selector: 'app-shortcuts-settings-dialog',
  standalone: false,
  templateUrl: './shortcuts-settings-dialog.component.html',
  styleUrl: './shortcuts-settings-dialog.component.scss',
})
export class ShortcutsSettingsDialogComponent implements OnDestroy {
  protected readonly shortcuts = inject(ShortcutsService);
  private readonly dialogRef = inject(MatDialogRef<ShortcutsSettingsDialogComponent>);

  @ViewChild('captureInput') private captureInput?: ElementRef<HTMLInputElement>;

  /** The action whose new combination is being recorded. */
  protected readonly capturingId = signal<ShortcutId | null>(null);
  protected readonly error = signal<{ id: ShortcutId; value: CaptureError } | null>(null);

  protected startCapture(action: ShortcutAction): void {
    this.error.set(null);
    this.capturingId.set(action.id);
    this.shortcuts.capturing.set(true); // pause the global listener
    setTimeout(() => this.captureInput?.nativeElement.focus());
  }

  protected cancelCapture(): void {
    this.capturingId.set(null);
    this.shortcuts.capturing.set(false);
  }

  protected onCaptureKeyDown(event: KeyboardEvent, action: ShortcutAction): void {
    if (event.key === 'Tab') {
      return; // normal focus move; blur ends the capture
    }
    event.preventDefault();
    event.stopPropagation(); // Esc must not close the whole dialog

    if (event.key === 'Escape') {
      this.error.set(null);
      this.cancelCapture();
      return;
    }

    const result = comboFromEvent(event);
    if (result.kind === 'ignore') {
      return; // only Alt / Shift pressed so far
    }
    if (result.kind === 'error') {
      this.error.set({ id: action.id, value: { key: `SHORTCUTS.ERRORS.${result.error}` } });
      return;
    }

    const outcome = this.shortcuts.rebind(action.id, result.combo);
    if (!outcome.ok) {
      this.error.set({
        id: action.id,
        value: { key: 'SHORTCUTS.ERRORS.CONFLICT', conflictLabelKey: outcome.conflictWith.labelKey },
      });
      return;
    }
    this.error.set(null);
    this.cancelCapture();
  }

  protected onCaptureBlur(): void {
    this.cancelCapture();
  }

  protected reset(action: ShortcutAction): void {
    this.shortcuts.reset(action.id);
    this.error.set(null);
  }

  protected resetAll(): void {
    this.shortcuts.resetAll();
    this.error.set(null);
  }

  protected close(): void {
    this.dialogRef.close();
  }

  ngOnDestroy(): void {
    this.cancelCapture(); // never leave the global listener paused
  }
}
