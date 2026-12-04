import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface CurrentUser {
  readonly id: string;
  readonly name: string;
  readonly roles: readonly string[];
}

/** The single place that knows who is signed in. Role checks are for display only; the server decides. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly _user = signal<CurrentUser | null>(null);

  readonly user = this._user.asReadonly();
  readonly isSignedIn = computed(() => this._user() !== null);

  async load(): Promise<void> {
    try {
      this._user.set(await firstValueFrom(this.http.get<CurrentUser>('/api/v1/me')));
    } catch {
      this._user.set(null);
    }
  }

  hasRole(role: string): boolean {
    return this._user()?.roles.includes(role) ?? false;
  }

  clear(): void {
    this._user.set(null);
  }
}
