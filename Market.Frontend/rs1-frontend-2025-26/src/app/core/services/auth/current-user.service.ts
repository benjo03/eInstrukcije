// src/app/core/services/auth/current-user.service.ts
import { Injectable, inject, computed } from '@angular/core';
import { AuthFacadeService } from './auth-facade.service';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private auth = inject(AuthFacadeService);

  /** Signal koji UI može čitati (readonly) */
  currentUser = computed(() => this.auth.currentUser());

  isAuthenticated = computed(() => this.auth.isAuthenticated());
  isAdmin = computed(() => this.auth.isAdmin());
  isTutor = computed(() => this.auth.isTutor());
  isStudent = computed(() => this.auth.isStudent());

  get snapshot() {
    return this.auth.currentUser();
  }

  /** Rule: admin → /admin; tutor → /tutor; student → /student; anyone else → / (public home). */
  getDefaultRoute(): string {
    const user = this.snapshot;
    if (!user) return '/auth/login';

    if (user.isAdmin) return '/admin';
    if (user.isTutor) return '/tutor';
    if (user.isStudent) return '/student';
    return '/';
  }
}
