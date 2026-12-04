import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-button',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <button [type]="type()" [disabled]="disabled() || busy()" [attr.aria-busy]="busy()">
      @if (busy()) {
        <span aria-hidden="true">…</span>
      }
      <ng-content />
    </button>
  `,
  styles: `
    button {
      font: inherit;
      padding: 0.5rem 1rem;
      border-radius: 6px;
      border: 1px solid var(--accent);
      background: var(--accent);
      color: #fff;
      cursor: pointer;
    }
    button:disabled {
      opacity: 0.6;
      cursor: not-allowed;
    }
    button:focus-visible {
      outline: 2px solid var(--text);
      outline-offset: 2px;
    }
  `,
})
export class Button {
  readonly type = input<'button' | 'submit'>('button');
  readonly disabled = input(false);
  readonly busy = input(false);
}
