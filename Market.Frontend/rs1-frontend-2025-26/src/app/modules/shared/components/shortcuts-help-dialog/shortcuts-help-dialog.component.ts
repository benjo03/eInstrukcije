import { Component, inject } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';

import { ShortcutsService } from '../../../../core/services/shortcuts/shortcuts.service';
import { ShortcutsSettingsDialogComponent } from '../shortcuts-settings-dialog/shortcuts-settings-dialog.component';

/** Small help dialog (opened by the help shortcut, Alt+K by default): the active bindings of the current role. */
@Component({
  selector: 'app-shortcuts-help-dialog',
  standalone: false,
  templateUrl: './shortcuts-help-dialog.component.html',
  styleUrl: './shortcuts-help-dialog.component.scss',
})
export class ShortcutsHelpDialogComponent {
  protected readonly shortcuts = inject(ShortcutsService);
  private readonly dialog = inject(MatDialog);
  private readonly dialogRef = inject(MatDialogRef<ShortcutsHelpDialogComponent>);

  protected customize(): void {
    this.dialogRef.close();
    this.dialog.open(ShortcutsSettingsDialogComponent, { autoFocus: false });
  }
}
