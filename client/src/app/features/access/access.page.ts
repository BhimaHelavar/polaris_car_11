import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { Alert } from '../../shared/ui/alert/alert';
import { Button } from '../../shared/ui/button/button';
import { FormField } from '../../shared/ui/form-field/form-field';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { safeReturnUrl } from './return-url';

@Component({
  selector: 'app-access-page',
  imports: [ReactiveFormsModule, PageHeader, FormField, Button, Alert],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-page-header title="Sign in" />
    <form [formGroup]="form" (ngSubmit)="submit()" class="login" novalidate>
      @if (error()) {
        <app-alert kind="error">{{ error() }}</app-alert>
      }
      <app-form-field label="User name" [required]="true">
        <input formControlName="userName" autocomplete="username" />
      </app-form-field>
      <app-form-field label="Password" [required]="true">
        <input formControlName="password" type="password" autocomplete="current-password" />
      </app-form-field>
      <app-button type="submit" [busy]="busy()" [disabled]="form.invalid">Sign in</app-button>
    </form>
  `,
  styles: `
    .login {
      display: grid;
      gap: 0.5rem;
      max-width: 22rem;
    }
    input {
      font: inherit;
      padding: 0.5rem;
      border: 1px solid var(--border);
      border-radius: 6px;
    }
    input:focus-visible {
      outline: 2px solid var(--accent);
    }
  `,
})
export class AccessPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly form = inject(FormBuilder).nonNullable.group({
    userName: ['', Validators.required],
    password: ['', Validators.required],
  });

  protected async submit(): Promise<void> {
    if (this.form.invalid || this.busy()) {
      return;
    }

    this.busy.set(true);
    this.error.set(null);
    try {
      const { userName, password } = this.form.getRawValue();
      await this.auth.signIn(userName, password);
      const returnUrl = safeReturnUrl(this.route.snapshot.queryParamMap.get('returnUrl'));
      await this.router.navigateByUrl(returnUrl);
    } catch (failure) {
      this.error.set(messageFor(failure));
      this.form.controls.password.reset();
    } finally {
      this.busy.set(false);
    }
  }
}

function messageFor(failure: unknown): string {
  if (failure instanceof HttpErrorResponse && failure.status === 401) {
    const detail = (failure.error as { detail?: string } | null)?.detail;
    return detail ?? 'Invalid user name or password.';
  }
  return 'Sign-in failed. Try again.';
}
