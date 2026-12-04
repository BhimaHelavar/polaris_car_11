import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Alert } from '../../shared/ui/alert/alert';
import { PageHeader } from '../../shared/ui/page-header/page-header';
import { CarForm } from './car-form';
import { CarsService } from './cars.service';
import { CarBody, problemMessage } from './raise.models';

@Component({
  selector: 'app-new-car-page',
  imports: [PageHeader, Alert, CarForm],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <app-page-header title="Raise a CAR" />
    @if (error()) {
      <app-alert kind="error">{{ error() }}</app-alert>
    }
    <app-car-form [busy]="busy()" (saved)="create($event)" (cancelled)="cancel()" />
  `,
})
export class NewCarPage {
  private readonly cars = inject(CarsService);
  private readonly router = inject(Router);

  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);

  protected async create(body: CarBody): Promise<void> {
    this.busy.set(true);
    this.error.set(null);
    try {
      const created = await this.cars.create(body);
      await this.router.navigate(['/cars', created.id]);
    } catch (failure) {
      this.error.set(problemMessage(failure, 'The CAR could not be raised. Try again.'));
    } finally {
      this.busy.set(false);
    }
  }

  protected cancel(): void {
    void this.router.navigate(['/cars']);
  }
}
