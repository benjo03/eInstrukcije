import { computed, inject, Injectable, signal } from '@angular/core';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { GetMeQueryDto } from '../../../api-services/auth/auth-api.model';

/**
 * Holds the header data of the logged-in student (GET auth/me): name and avatar.
 * The layout loads it; the profile page calls setProfileImageUrl / setName after a save,
 * so the header updates without another request.
 */
@Injectable({ providedIn: 'root' })
export class StudentAccountService {
  private authApi = inject(AuthApiService);

  private _me = signal<GetMeQueryDto | null>(null);

  me = this._me.asReadonly();
  fullName = computed(() => {
    const me = this._me();
    return me ? `${me.firstname} ${me.lastname}`.trim() : '';
  });
  profileImageUrl = computed(() => this._me()?.profileImageUrl ?? null);

  load(): void {
    this.authApi.me().subscribe({
      next: (me) => this._me.set(me),
      error: (err) => console.error('Load current user error:', err),
    });
  }

  /** Called after a successful photo upload: the header avatar shows the new image. */
  setProfileImageUrl(url: string): void {
    this._me.update((me) => (me ? { ...me, profileImageUrl: url } : me));
  }

  /** Called after a successful profile save. */
  setName(firstname: string, lastname: string): void {
    this._me.update((me) => (me ? { ...me, firstname, lastname } : me));
  }

  clear(): void {
    this._me.set(null);
  }
}
