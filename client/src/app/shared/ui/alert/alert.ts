import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type AlertKind = 'error' | 'success' | 'info';

@Component({
  selector: 'app-alert',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<div
    class="alert"
    [class]="kind()"
    [attr.role]="kind() === 'error' ? 'alert' : 'status'"
  >
    <ng-content />
  </div>`,
  styles: `
    .alert {
      padding: 0.75rem 1rem;
      border-radius: 6px;
      border: 1px solid;
    }
    .error {
      color: var(--danger);
      border-color: var(--danger);
    }
    .success {
      color: var(--ok);
      border-color: var(--ok);
    }
    .info {
      color: var(--accent);
      border-color: var(--accent);
    }
  `,
})
export class Alert {
  readonly kind = input<AlertKind>('info');
}
