import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';

export interface AttachmentItem {
  readonly id: string;
  readonly carId: string;
  readonly fileName: string;
  readonly contentType: string;
  readonly sizeBytes: number;
  readonly uploadedBy: string;
  readonly uploadedAt: string;
}

/** The only place the Evidence screens talk to the API. */
@Injectable({ providedIn: 'root' })
export class EvidenceService {
  private readonly http = inject(HttpClient);

  list(carId: string): Promise<AttachmentItem[]> {
    return firstValueFrom(this.http.get<AttachmentItem[]>(`/api/v1/cars/${carId}/attachments`));
  }

  upload(carId: string, file: File): Promise<AttachmentItem> {
    const form = new FormData();
    form.append('file', file, file.name);
    return firstValueFrom(
      this.http.post<AttachmentItem>(`/api/v1/cars/${carId}/attachments`, form),
    );
  }

  remove(attachmentId: string): Promise<unknown> {
    return firstValueFrom(this.http.delete(`/api/v1/attachments/${attachmentId}`));
  }

  /** Fetches the bytes through the API (the only way to them), so errors can be shown in the panel. */
  download(attachmentId: string): Promise<Blob> {
    return firstValueFrom(
      this.http.get(`/api/v1/attachments/${attachmentId}/file`, { responseType: 'blob' }),
    );
  }
}
