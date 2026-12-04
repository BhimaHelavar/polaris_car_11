import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { Alert } from '../../shared/ui/alert/alert';
import { EmptyState } from '../../shared/ui/empty-state/empty-state';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { statusLabel } from '../../shared/ui/status-badge/car-status';
import { StatusBadge } from '../../shared/ui/status-badge/status-badge';
import { DashboardSummary, describeActivity } from './dashboard.models';

/** Landing page after sign-in: where things stand, what is mine, and what just happened. */
@Component({
  selector: 'app-dashboard-page',
  imports: [PageHeader, Alert, EmptyState, StatusBadge, RouterLink, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-page-header [title]="'Welcome, ' + firstName()" />

    @if (failed()) {
      <app-alert kind="error">The dashboard could not be loaded. Try again in a moment.</app-alert>
    } @else if (summary(); as s) {
      <section class="tiles" aria-label="Key numbers">
        <a class="tile" routerLink="/cars">
          <span class="value">{{ s.openCars }}</span>
          <span class="label">Open CARs</span>
        </a>
        <a class="tile" routerLink="/workflow">
          <span class="value">{{ s.myQueue }}</span>
          <span class="label">Waiting on me</span>
        </a>
        <a class="tile" [class.alert]="s.overdue > 0" routerLink="/cars">
          <span class="value">{{ s.overdue }}</span>
          <span class="label">Overdue</span>
        </a>
        <a class="tile" routerLink="/cars">
          <span class="value">{{ s.awaitingVerification }}</span>
          <span class="label">Awaiting verification</span>
        </a>
        <a class="tile" routerLink="/activity">
          <span class="value">{{ s.unreadNotifications }}</span>
          <span class="label">Unread notifications</span>
        </a>
      </section>

      <div class="columns">
        <section class="card" aria-labelledby="by-status">
          <h2 id="by-status">CARs by stage</h2>
          <ul class="bars">
            @for (row of s.byStatus; track row.status) {
              <li>
                <span class="name">{{ label(row.status) }}</span>
                <span class="track" aria-hidden="true">
                  <span class="fill" [style.width.%]="(row.count / maxCount()) * 100"></span>
                </span>
                <span class="count">{{ row.count }}</span>
              </li>
            }
          </ul>
        </section>

        <section class="card" aria-labelledby="my-cars">
          <h2 id="my-cars">My CARs</h2>
          @if (s.myCars.length === 0) {
            <app-empty-state message="Nothing is assigned to you right now." />
          } @else {
            <ul class="rows">
              @for (car of s.myCars; track car.id) {
                <li>
                  <a [routerLink]="['/cars', car.id]" class="car">
                    <strong>{{ car.number }}</strong>
                    <span class="title">{{ car.title }}</span>
                  </a>
                  <app-status-badge [status]="car.status" />
                  <span class="due" [class.late]="car.isOverdue">
                    @if (car.dueDate) {
                      Due {{ car.dueDate | date: 'd MMM yyyy' }}
                      @if (car.isOverdue) {
                        (overdue)
                      }
                    } @else {
                      No due date
                    }
                  </span>
                </li>
              }
            </ul>
          }
        </section>

        <section class="card wide" aria-labelledby="recent">
          <h2 id="recent">Recent activity</h2>
          @if (s.recent.length === 0) {
            <app-empty-state message="No activity yet." />
          } @else {
            <ol class="rows">
              @for (item of s.recent; track $index) {
                <li>
                  <span>
                    <strong>{{ item.userName }}</strong> {{ describe(item) }}
                  </span>
                  <time class="due" [attr.datetime]="item.at">{{
                    item.at | date: 'd MMM, HH:mm'
                  }}</time>
                </li>
              }
            </ol>
          }
        </section>
      </div>
    } @else {
      <p class="muted" role="status">Loading the dashboard...</p>
    }
  `,
  styles: `
    .tiles {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(10rem, 1fr));
      gap: 0.75rem;
      margin-bottom: 1rem;
    }
    .tile {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
      padding: 1rem;
      border: 1px solid var(--border);
      border-radius: 8px;
      color: var(--text);
      text-decoration: none;
    }
    .tile:hover,
    .tile:focus-visible {
      border-color: var(--accent);
    }
    .tile.alert {
      border-color: var(--danger);
    }
    .tile.alert .value {
      color: var(--danger);
    }
    .value {
      font-size: 2rem;
      font-weight: 600;
    }
    .label,
    .muted {
      color: var(--muted);
    }
    .columns {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(20rem, 1fr));
      gap: 1rem;
    }
    .card {
      border: 1px solid var(--border);
      border-radius: 8px;
      padding: 1rem;
    }
    .card.wide {
      grid-column: 1 / -1;
    }
    h2 {
      font-size: 1.1rem;
      margin: 0 0 0.75rem;
    }
    ul,
    ol {
      list-style: none;
      margin: 0;
      padding: 0;
    }
    .bars li {
      display: grid;
      grid-template-columns: 9rem 1fr 2rem;
      gap: 0.5rem;
      align-items: center;
      padding: 0.25rem 0;
    }
    .track {
      height: 0.75rem;
      background: var(--accent-soft);
      border-radius: 999px;
      overflow: hidden;
    }
    .fill {
      display: block;
      height: 100%;
      background: var(--accent);
    }
    .count {
      text-align: right;
      font-variant-numeric: tabular-nums;
    }
    .rows li {
      display: flex;
      flex-wrap: wrap;
      gap: 0.5rem 0.75rem;
      align-items: center;
      justify-content: space-between;
      padding: 0.5rem 0;
      border-top: 1px solid var(--border);
    }
    .rows li:first-child {
      border-top: 0;
    }
    .car {
      display: flex;
      gap: 0.5rem;
      color: var(--text);
      text-decoration: none;
      flex: 1 1 12rem;
    }
    .title {
      color: var(--muted);
    }
    .due {
      color: var(--muted);
      font-size: 0.875rem;
    }
    .due.late {
      color: var(--danger);
      font-weight: 600;
    }
  `,
})
export class DashboardPage {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  protected readonly summary = signal<DashboardSummary | null>(null);
  protected readonly failed = signal(false);
  protected readonly maxCount = computed(() =>
    Math.max(1, ...(this.summary()?.byStatus.map((row) => row.count) ?? [])),
  );
  protected readonly firstName = computed(
    () => this.auth.user()?.displayName.split(' ')[0] ?? 'there',
  );
  protected readonly label = statusLabel;
  protected readonly describe = describeActivity;

  constructor() {
    void this.load();
  }

  private async load(): Promise<void> {
    try {
      this.summary.set(await firstValueFrom(this.http.get<DashboardSummary>('/api/v1/dashboard')));
    } catch {
      this.failed.set(true);
    }
  }
}
