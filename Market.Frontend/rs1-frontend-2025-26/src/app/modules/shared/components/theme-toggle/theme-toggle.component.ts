import { Component, inject, input } from '@angular/core';
import { ThemeService } from '../../../../core/services/theme.service';

/**
 * One toggle for all layouts (D23).
 * variant "sidebar": full-width button for the sidebar header of the admin, tutor and student layouts.
 * variant "floating": round button in the corner, for the public and auth pages.
 */
@Component({
  selector: 'app-theme-toggle',
  standalone: false,
  templateUrl: './theme-toggle.component.html',
  styleUrl: './theme-toggle.component.scss',
  host: {
    '[class.is-sidebar]': "variant() === 'sidebar'",
    '[class.is-floating]': "variant() === 'floating'",
    '[class.is-inline]': "variant() === 'inline'",
  },
})
export class ThemeToggleComponent {
  protected readonly theme = inject(ThemeService);

  readonly variant = input<'sidebar' | 'floating' | 'inline'>('sidebar');
}
