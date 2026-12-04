import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Alert } from '../../shared/ui/alert/alert';
import { EmptyState } from '../../shared/ui/empty-state/empty-state';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { CAR_STATUSES, statusLabel } from '../../shared/ui/status-badge/car-status';
import { StatusBadge } from '../../shared/ui/status-badge/status-badge';
import { CarsService } from './cars.service';
import { CarListItem } from './raise.models';

@Component({
  selector: 'app-raise-page',
  imports: [PageHeader, EmptyState, Alert, StatusBadge, RouterLink, FormsModule, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="head">
      <app-page-header title="CARs" />
      <a class="new" routerLink="/cars/new">Raise a CAR</a>
    </div>

    <div class="filters" role="search">
      <label>
        Search
        <input
          type="search"
          [ngModel]="search()"
          (ngModelChange)="search.set($event)"
          (keyup.enter)="load()"
        />
      </label>
      <label>
        Status
        <select [ngModel]="status()" (ngModelChange)="status.set($event); load()">
          <option value="">All</option>
          @for (s of statuses; track s) {
            <option [value]="s">{{ label(s) }}</option>
          }
        </select>
      </label>
      <label class="check">
        <input type="checkbox" [ngModel]="mine()" (ngModelChange)="mine.set($event); load()" />
        Mine only
      </label>
      <button type="button" (click)="load()">Apply</button>
    </div>

    @if (failed()) {
      <app-alert kind="error">The list could not be loaded. Try again in a moment.</app-alert>
    } @else if (items(); as rows) {
      @if (rows.length === 0) {
        <app-empty-state message="No CARs match. Raise one, or clear the filters." />
      } @else {
        <table>
          <caption class="sr">
            CARs
          </caption>
          <thead>
            <tr>
              <th scope="col">Number</th>
              <th scope="col">Title</th>
              <th scope="col">Status</th>
              <th scope="col">Severity</th>
              <th scope="col">Due</th>
            </tr>
          </thead>
          <tbody>
            @for (car of rows; track car.id) {
              <tr>
                <td>
                  <a [routerLink]="['/cars', car.id]">{{ car.number }}</a>
                </td>
                <td>{{ car.title }}</td>
                <td><app-status-badge [status]="car.status" /></td>
                <td>{{ car.severity }}</td>
                <td>{{ car.dueDate ? (car.dueDate | date: 'd MMM yyyy') : '-' }}</td>
              </tr>
            }
          </tbody>
        </table>
      }
    } @else {
      <p class="muted" role="status">Loading CARs...</p>
    }
  `,
  styles: `
    .head {
      display: flex;
      justify-content: space-between;
      align-items: baseline;
    }
    .new {
      background: var(--accent);
      color: #fff;
      padding: 0.5rem 1rem;
      border-radius: 6px;
    }
    .filters {
      display: flex;
      flex-wrap: wrap;
      gap: 1rem;
      align-items: end;
      margin-bottom: 1rem;
    }
    .filters label {
      display: grid;
      gap: 0.25rem;
    }
    .filters .check {
      display: flex;
      gap: 0.5rem;
      align-items: center;
    }
    input,
    select,
    button {
      font: inherit;
      padding: 0.375rem 0.5rem;
      border: 1px solid var(--border);
      border-radius: 6px;
    }
    table {
      width: 100%;
      border-collapse: collapse;
    }
    th,
    td {
      text-align: left;
      padding: 0.5rem;
      border-bottom: 1px solid var(--border);
    }
    .muted {
      color: var(--muted);
    }
    .sr {
      position: absolute;
      left: -9999px;
    }
  `,
})
export class RaisePage {
  private readonly cars = inject(CarsService);

  protected readonly statuses = CAR_STATUSES;
  protected readonly label = statusLabel;
  protected readonly search = signal('');
  protected readonly status = signal('');
  protected readonly mine = signal(false);
  protected readonly items = signal<CarListItem[] | null>(null);
  protected readonly failed = signal(false);

  constructor() {
    void this.load();
  }

  protected async load(): Promise<void> {
    this.failed.set(false);
    try {
      this.items.set(
        await this.cars.list({
          status: this.status(),
          search: this.search(),
          mine: this.mine(),
        }),
      );
    } catch {
      this.failed.set(true);
    }
  }
}
