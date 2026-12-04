import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Alert } from '../../shared/ui/alert/alert';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { StatusBadge } from '../../shared/ui/status-badge/status-badge';
import { HistoryPanel } from '../activity/history-panel';
import { EvidencePanel } from '../evidence/evidence-panel';
import { WorkflowPanel } from '../workflow/workflow-panel';
import { CarForm } from './car-form';
import { CarsService } from './cars.service';
import { CarBody, CarDetails, problemMessage } from './raise.models';

/**
 * CAR detail page. Raise owns it and only hosts the panels of the other slices.
 * When a panel reports a change, the version goes up and every panel reloads.
 */
@Component({
  selector: 'app-car-detail-page',
  imports: [
    PageHeader,
    Alert,
    StatusBadge,
    CarForm,
    RouterLink,
    DatePipe,
    WorkflowPanel,
    EvidencePanel,
    HistoryPanel,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <a routerLink="/cars" class="back">All CARs</a>
    @if (error()) {
      <app-alert kind="error">{{ error() }}</app-alert>
    }
    @if (car(); as c) {
      <app-page-header [title]="c.number + ': ' + c.title" />
      @if (editing()) {
        <app-car-form
          submitLabel="Save changes"
          [initial]="body()"
          [busy]="busy()"
          (saved)="save($event)"
          (cancelled)="editing.set(false)"
        />
      } @else {
        <section class="card" aria-label="CAR summary">
          <dl>
            <dt>Status</dt>
            <dd><app-status-badge [status]="c.status" /></dd>
            <dt>Severity</dt>
            <dd>{{ c.severity }}</dd>
            <dt>Due</dt>
            <dd>{{ c.dueDate ? (c.dueDate | date: 'd MMM yyyy') : 'No due date' }}</dd>
            <dt>Raised by</dt>
            <dd>{{ c.initiatorName }} on {{ c.createdAt | date: 'd MMM yyyy' }}</dd>
            <dt>Owner</dt>
            <dd>{{ c.ownerName ?? 'Not assigned yet' }}</dd>
          </dl>
          <p class="description">{{ c.description }}</p>
          @if (c.canEdit) {
            <button type="button" (click)="editing.set(true)">Edit</button>
          }
        </section>
      }
    }
    <app-workflow-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
    <app-evidence-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
    <app-history-panel [carId]="carId" [version]="version()" (changed)="refresh()" />
  `,
  styles: `
    .back {
      display: inline-block;
      margin-bottom: 0.5rem;
    }
    .card {
      border: 1px solid var(--border);
      border-radius: 8px;
      padding: 1rem;
      margin-bottom: 1rem;
    }
    dl {
      display: grid;
      grid-template-columns: 8rem 1fr;
      gap: 0.5rem;
      margin: 0 0 1rem;
    }
    dt {
      color: var(--muted);
    }
    dd {
      margin: 0;
    }
    .description {
      white-space: pre-wrap;
    }
    button {
      font: inherit;
      padding: 0.375rem 1rem;
      border: 1px solid var(--border);
      border-radius: 6px;
      cursor: pointer;
    }
  `,
})
export class CarDetailPage {
  private readonly cars = inject(CarsService);

  protected readonly carId = inject(ActivatedRoute).snapshot.paramMap.get('id') ?? '';
  protected readonly version = signal(0);
  protected readonly car = signal<CarDetails | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly editing = signal(false);
  protected readonly busy = signal(false);
  protected readonly body = computed<CarBody | null>(() => {
    const c = this.car();
    return c
      ? { title: c.title, description: c.description, severity: c.severity, dueDate: c.dueDate }
      : null;
  });

  constructor() {
    void this.load();
  }

  protected refresh(): void {
    this.version.update((v) => v + 1);
    void this.load();
  }

  protected async save(body: CarBody): Promise<void> {
    this.busy.set(true);
    this.error.set(null);
    try {
      await this.cars.update(this.carId, body);
      this.editing.set(false);
      this.refresh();
    } catch (failure) {
      this.error.set(problemMessage(failure, 'The changes could not be saved.'));
    } finally {
      this.busy.set(false);
    }
  }

  private async load(): Promise<void> {
    try {
      this.car.set(await this.cars.get(this.carId));
    } catch (failure) {
      this.error.set(problemMessage(failure, 'This CAR could not be loaded.'));
    }
  }
}
