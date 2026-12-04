import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { WorkflowPanel } from '../workflow/workflow-panel';
import { EvidencePanel } from '../evidence/evidence-panel';
import { HistoryPanel } from '../activity/history-panel';

/**
 * CAR detail page. Raise owns it and only hosts the panels of the other slices.
 * When a panel reports a change, the version goes up and every panel reloads.
 */
@Component({
  selector: 'app-car-detail-page',
  imports: [PageHeader, WorkflowPanel, EvidencePanel, HistoryPanel],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-page-header title="CAR details" />
    <app-workflow-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
    <app-evidence-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
    <app-history-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
  `,
})
export class CarDetailPage {
  protected readonly carId = inject(ActivatedRoute).snapshot.paramMap.get('id') ?? '';
  protected readonly version = signal(0);

  protected refresh(): void {
    this.version.update((v) => v + 1);
  }
}
