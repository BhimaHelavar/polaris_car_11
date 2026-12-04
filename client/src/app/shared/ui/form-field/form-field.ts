import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** Label + control + error text, wired for screen readers. Put the control inside as content. */
@Component({
  selector: 'app-form-field',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <!-- The projected control sits inside this label, which is what associates them. -->
    <!-- eslint-disable-next-line @angular-eslint/template/label-has-associated-control -->
    <label class="field">
      <span class="label"
        >{{ label() }}
        @if (required()) {
          <span aria-hidden="true"> *</span>
        }
      </span>
      <ng-content />
      @if (error()) {
        <span class="error" role="alert">{{ error() }}</span>
      }
    </label>
  `,
  styles: `
    .field {
      display: grid;
      gap: 0.25rem;
      margin-bottom: 1rem;
    }
    .label {
      font-weight: 600;
    }
    .error {
      color: var(--danger);
      font-size: 0.875rem;
    }
  `,
})
export class FormField {
  readonly label = input.required<string>();
  readonly required = input(false);
  readonly error = input<string | null>(null);
}
