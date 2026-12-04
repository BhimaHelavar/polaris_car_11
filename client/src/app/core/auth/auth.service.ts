import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface CurrentUser {
  readonly id: string;
  readonly displayName: string;
  /** One of the ROLES values, or an empty string for a signed-in user with no role. */
  readonly role: string;
}

/** Lowest to highest. A higher role includes every lower one. Mirrors the server's Roles class. */
export const ROLES = ['Car.Initiator', 'Car.Owner', 'Car.Approver'] as const;

/** The single place that knows who is signed in. Role checks are for display only; the server decides. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly _user = signal<CurrentUser | null>(null);

  readonly user = this._user.asReadonly();
  readonly isSignedIn = computed(() => this._user() !== null);

  /** Asks the server who is signed in. Never throws: no session simply means signed out. */
  async load(): Promise<void> {
    try {
      this._user.set(await firstValueFrom(this.http.get<CurrentUser>('/api/v1/me')));
    } catch {
      this._user.set(null);
    }
  }

  async signIn(userName: string, password: string): Promise<void> {
    const user = await firstValueFrom(
      this.http.post<CurrentUser>('/auth/login', { userName, password }),
    );
    this._user.set(user);
  }

  async signOut(): Promise<void> {
    try {
      await firstValueFrom(this.http.post<void>('/auth/logout', {}));
    } finally {
      this._user.set(null);
    }
  }

  /** True when the user holds this role or a higher one. */
  hasRole(role: (typeof ROLES)[number]): boolean {
    const held = ROLES.indexOf((this._user()?.role ?? '') as (typeof ROLES)[number]);
    return held >= ROLES.indexOf(role);
  }

  clear(): void {
    this._user.set(null);
  }
}
