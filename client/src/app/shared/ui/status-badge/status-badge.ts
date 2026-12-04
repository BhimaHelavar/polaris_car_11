import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { CarStatus, statusLabel } from './car-status';

/** Status is always shown as text, never as colour alone. */
@Component({
  selector: 'app-status-badge',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<span class="badge" [attr.data-status]="status()">{{ label() }}</span>`,
  styles: `
    .badge {
      display: inline-block;
      padding: 0.125rem 0.5rem;
      border-radius: 999px;
      border: 1px solid var(--border);
      font-size: 0.8125rem;
    }
    [data-status='Closed'] {
      color: var(--ok);
      border-color: var(--ok);
    }
    [data-status='Cancelled'] {
      color: var(--muted);
    }
    [data-status='Verification'] {
      color: var(--warn);
      border-color: var(--warn);
    }
  `,
})
export class StatusBadge {
  readonly status = input.required<CarStatus>();
  protected readonly label = computed(() => statusLabel(this.status()));
}
