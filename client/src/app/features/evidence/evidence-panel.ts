import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/**
 * Panel contract (shared by all slices): the CAR detail page, owned by Raise, places this component.
 * Inputs: carId, and version (the page bumps it when any panel changes data, so panels reload).
 * Output: changed (emit it after this panel writes something).
 */
@Component({
  selector: 'app-evidence-panel',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="panel" aria-labelledby="app-evidence-panel-title">
      <h2 id="app-evidence-panel-title">Evidence</h2>
      <p class="muted">
        The evidence panel has not been built yet (CAR {{ carId() }}, version {{ version() }}).
      </p>
    </section>
  `,
  styles: `
    .panel {
      border: 1px solid var(--border);
      border-radius: 8px;
      padding: 1rem;
      margin-bottom: 1rem;
    }
    h2 {
      font-size: 1.1rem;
      margin: 0 0 0.5rem;
    }
    .muted {
      color: var(--muted);
      margin: 0;
    }
  `,
})
export class EvidencePanel {
  readonly carId = input.required<string>();
  readonly version = input(0);
  readonly changed = output<void>();
}
