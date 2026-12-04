import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-page-header',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `<h1>{{ title() }}</h1>`,
  styles: `
    h1 {
      font-size: 1.5rem;
      margin: 0 0 1rem;
    }
  `,
})
export class PageHeader {
  readonly title = input.required<string>();
}
