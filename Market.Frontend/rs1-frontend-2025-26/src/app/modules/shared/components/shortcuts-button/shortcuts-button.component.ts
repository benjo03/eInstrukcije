import { Component, inject, input } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ShortcutsSettingsDialogComponent } from '../shortcuts-settings-dialog/shortcuts-settings-dialog.component';

/**
 * Opens the shortcuts settings dialog (D23). Same two variants as app-theme-toggle:
 * "sidebar" for the admin, tutor and student layouts, "floating" for the public and auth pages.
 */
@Component({
  selector: 'app-shortcuts-button',
  standalone: false,
  templateUrl: './shortcuts-button.component.html',
  styleUrl: './shortcuts-button.component.scss',
  host: {
    '[class.is-sidebar]': "variant() === 'sidebar'",
    '[class.is-floating]': "variant() === 'floating'",
    '[class.is-inline]': "variant() === 'inline'",
  },
})
export class ShortcutsButtonComponent {
  private readonly dialog = inject(MatDialog);

  readonly variant = input<'sidebar' | 'floating' | 'inline'>('sidebar');

  open(): void {
    this.dialog.open(ShortcutsSettingsDialogComponent, { autoFocus: false });
  }
}
