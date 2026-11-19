import { Component, computed, inject } from '@angular/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

/** Shell of the public pages: header menu, routed page, footer. */
@Component({
  selector: 'app-public-layout',
  standalone: false,
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.scss',
})
export class PublicLayoutComponent {
  private readonly auth = inject(AuthFacadeService);

  readonly isAuthenticated = this.auth.isAuthenticated;
  readonly currentYear = new Date().getFullYear();

  /** Role home of the logged-in user (same targets as the Alt+H shortcut). */
  readonly roleHome = computed(() => {
    if (this.auth.isAdmin()) return '/admin/subjects';
    if (this.auth.isTutor()) return '/tutor';
    if (this.auth.isStudent()) return '/student';
    return '/';
  });
}
