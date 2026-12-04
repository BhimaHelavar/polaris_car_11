import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  effect,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { DatePipe } from '@angular/common';
import { Alert } from '../../shared/ui/alert/alert';
import { Button } from '../../shared/ui/button/button';
import { EmptyState } from '../../shared/ui/empty-state/empty-state';
import {
  ALLOWED_EXTENSIONS,
  checkFile,
  formatSize,
  problemMessage,
  problemMessageFromBlob,
  saveBlob,
} from './evidence-rules';
import { AttachmentItem, EvidenceService } from './evidence.service';

/**
 * Panel contract (shared by all slices): the CAR detail page, owned by Raise, places this component.
 * Inputs: carId, and version (the page bumps it when any panel changes data, so panels reload).
 * Output: changed (emit it after this panel writes something).
 */
@Component({
  selector: 'app-evidence-panel',
  imports: [Alert, Button, EmptyState, DatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="panel" aria-labelledby="app-evidence-panel-title">
      <h2 id="app-evidence-panel-title">Evidence</h2>

      <form class="attach" (submit)="attach($event)">
        <label for="evidence-file">Choose a file to attach</label>
        <input
          #picker
          id="evidence-file"
          type="file"
          [accept]="accept"
          aria-describedby="evidence-file-hint"
          (change)="choose(picker.files)"
        />
        <app-button type="submit" [busy]="uploading()" [disabled]="!selected()">Attach</app-button>
        <p id="evidence-file-hint" class="muted">Allowed: {{ accept }}. Largest file: 5 MB.</p>
      </form>

      @if (message(); as text) {
        <app-alert [kind]="messageKind()">{{ text }}</app-alert>
      }

      @if (loadFailed()) {
        <app-alert kind="error">The attached files could not be loaded.</app-alert>
      } @else if (items().length === 0) {
        <app-empty-state message="No files are attached to this CAR yet." />
      } @else {
        <table>
          <caption class="visually-hidden">
            Files attached to this CAR
          </caption>
          <thead>
            <tr>
              <th scope="col">File</th>
              <th scope="col">Size</th>
              <th scope="col">Added by</th>
              <th scope="col">Added on</th>
              <th scope="col">Actions</th>
            </tr>
          </thead>
          <tbody>
            @for (item of items(); track item.id) {
              <tr>
                <td>{{ item.fileName }}</td>
                <td>{{ size(item.sizeBytes) }}</td>
                <td>{{ item.uploadedBy }}</td>
                <td>{{ item.uploadedAt | date: 'medium' }}</td>
                <td>
                  <app-button [busy]="downloading() === item.id" (click)="download(item)">
                    Download<span class="visually-hidden"> {{ item.fileName }}</span>
                  </app-button>
                  @if (confirmingRemove() === item.id) {
                    <app-button [busy]="removing() === item.id" (click)="remove(item)">
                      Confirm remove<span class="visually-hidden"> {{ item.fileName }}</span>
                    </app-button>
                    <app-button
                      [disabled]="removing() === item.id"
                      (click)="confirmingRemove.set(null)"
                    >
                      Cancel<span class="visually-hidden"> removing {{ item.fileName }}</span>
                    </app-button>
                  } @else {
                    <app-button (click)="confirmingRemove.set(item.id)">
                      Remove<span class="visually-hidden"> {{ item.fileName }}</span>
                    </app-button>
                  }
                </td>
              </tr>
            }
          </tbody>
        </table>
      }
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
      font-size: 0.875rem;
    }
    .attach {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 0.75rem;
      margin-bottom: 1rem;
    }
    .attach label {
      font-weight: 600;
    }
    .attach .muted {
      flex-basis: 100%;
    }
    app-alert {
      display: block;
      margin-bottom: 1rem;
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
    .visually-hidden {
      position: absolute;
      width: 1px;
      height: 1px;
      overflow: hidden;
      clip: rect(0 0 0 0);
      white-space: nowrap;
    }
  `,
})
export class EvidencePanel {
  private readonly evidence = inject(EvidenceService);
  private readonly picker = viewChild.required<ElementRef<HTMLInputElement>>('picker');
  private alive = true;

  readonly carId = input.required<string>();
  readonly version = input(0);
  readonly changed = output<void>();

  protected readonly accept = ALLOWED_EXTENSIONS.join(',');
  protected readonly items = signal<AttachmentItem[]>([]);
  protected readonly loadFailed = signal(false);
  protected readonly selected = signal<File | null>(null);
  protected readonly uploading = signal(false);
  protected readonly downloading = signal<string | null>(null);
  protected readonly confirmingRemove = signal<string | null>(null);
  protected readonly removing = signal<string | null>(null);
  protected readonly message = signal<string | null>(null);
  protected readonly messageKind = signal<'error' | 'success'>('success');
  protected readonly size = formatSize;

  constructor() {
    inject(DestroyRef).onDestroy(() => (this.alive = false));

    // Reload whenever the CAR changes or another panel reports a change.
    effect(() => {
      const id = this.carId();
      this.version();
      void this.load(id);
    });
  }

  protected choose(files: FileList | null): void {
    const file = files?.item(0) ?? null;
    this.message.set(null);

    const problem = file ? checkFile(file) : null;
    if (file && problem) {
      this.show('error', problem);
      this.clearPicker();
      return;
    }
    this.selected.set(file);
  }

  protected async attach(event: Event): Promise<void> {
    event.preventDefault();
    const file = this.selected();
    if (!file || this.uploading()) {
      return;
    }

    this.uploading.set(true);
    this.message.set(null);
    try {
      await this.evidence.upload(this.carId(), file);
      this.show('success', `${file.name} was attached.`);
      this.clearPicker();
      await this.load(this.carId());
      this.changed.emit();
    } catch (error) {
      this.show('error', problemMessage(error, 'The file could not be attached. Try again.'));
    } finally {
      this.uploading.set(false);
    }
  }

  protected async remove(item: AttachmentItem): Promise<void> {
    if (this.removing()) {
      return;
    }

    this.removing.set(item.id);
    this.message.set(null);
    try {
      await this.evidence.remove(item.id);
      this.show('success', `${item.fileName} was removed.`);
      await this.load(this.carId());
      this.changed.emit();
    } catch (error) {
      this.show('error', problemMessage(error, 'The file could not be removed. Try again.'));
    } finally {
      this.removing.set(null);
      this.confirmingRemove.set(null);
    }
  }

  protected async download(item: AttachmentItem): Promise<void> {
    if (this.downloading()) {
      return;
    }

    this.downloading.set(item.id);
    this.message.set(null);
    try {
      saveBlob(await this.evidence.download(item.id), item.fileName);
    } catch (error) {
      this.show('error', await problemMessageFromBlob(error, 'The file could not be downloaded.'));
    } finally {
      this.downloading.set(null);
    }
  }

  private async load(carId: string): Promise<void> {
    try {
      const items = await this.evidence.list(carId);
      if (this.alive) {
        this.items.set(items);
        this.loadFailed.set(false);
      }
    } catch {
      if (this.alive) {
        this.loadFailed.set(true);
      }
    }
  }

  private show(kind: 'error' | 'success', text: string): void {
    this.messageKind.set(kind);
    this.message.set(text);
  }

  private clearPicker(): void {
    this.picker().nativeElement.value = '';
    this.selected.set(null);
  }
}
