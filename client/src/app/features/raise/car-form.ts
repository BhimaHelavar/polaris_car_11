import { ChangeDetectionStrategy, Component, effect, input, output } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { inject } from '@angular/core';
import { Button } from '../../shared/ui/button/button';
import { FormField } from '../../shared/ui/form-field/form-field';
import { CarBody, SEVERITIES } from './raise.models';

/** The raise/edit form, shared by the "new" page and the edit mode of the detail page. */
@Component({
  selector: 'app-car-form',
  imports: [ReactiveFormsModule, FormField, Button],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <form [formGroup]="form" (ngSubmit)="submit()" novalidate class="form">
      <app-form-field label="Title" [required]="true" [error]="titleError()">
        <input formControlName="title" maxlength="200" />
      </app-form-field>
      <app-form-field label="Description" [required]="true">
        <textarea formControlName="description" rows="5" maxlength="4000"></textarea>
      </app-form-field>
      <app-form-field label="Severity" [required]="true">
        <select formControlName="severity">
          @for (s of severities; track s) {
            <option [value]="s">{{ s }}</option>
          }
        </select>
      </app-form-field>
      <app-form-field label="Due date">
        <input formControlName="dueDate" type="date" />
      </app-form-field>
      <div class="actions">
        <app-button type="submit" [busy]="busy()" [disabled]="form.invalid">{{
          submitLabel()
        }}</app-button>
        <button type="button" class="cancel" (click)="cancelled.emit()">Cancel</button>
      </div>
    </form>
  `,
  styles: `
    .form {
      display: grid;
      max-width: 40rem;
    }
    input,
    textarea,
    select {
      font: inherit;
      padding: 0.5rem;
      border: 1px solid var(--border);
      border-radius: 6px;
    }
    input:focus-visible,
    textarea:focus-visible,
    select:focus-visible {
      outline: 2px solid var(--accent);
    }
    .actions {
      display: flex;
      gap: 0.75rem;
      align-items: center;
    }
    .cancel {
      font: inherit;
      background: none;
      border: 1px solid var(--border);
      border-radius: 6px;
      padding: 0.5rem 1rem;
      cursor: pointer;
    }
  `,
})
export class CarForm {
  readonly initial = input<CarBody | null>(null);
  readonly busy = input(false);
  readonly submitLabel = input('Raise CAR');
  readonly saved = output<CarBody>();
  readonly cancelled = output<void>();

  protected readonly severities = SEVERITIES;
  protected readonly form = inject(FormBuilder).nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required, Validators.maxLength(4000)]],
    severity: ['Major' as CarBody['severity'], Validators.required],
    dueDate: [''],
  });

  constructor() {
    effect(() => {
      const initial = this.initial();
      if (initial) {
        this.form.setValue({
          title: initial.title,
          description: initial.description,
          severity: initial.severity,
          dueDate: initial.dueDate ?? '',
        });
      }
    });
  }

  protected titleError(): string | null {
    const control = this.form.controls.title;
    return control.touched && control.invalid ? 'Enter a title of up to 200 characters.' : null;
  }

  protected submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) {
      return;
    }
    const value = this.form.getRawValue();
    this.saved.emit({
      title: value.title.trim(),
      description: value.description.trim(),
      severity: value.severity,
      dueDate: value.dueDate || null,
    });
  }
}
