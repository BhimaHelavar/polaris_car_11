import { HttpErrorResponse } from '@angular/common/http';

export const MAX_ATTACHMENT_BYTES = 5 * 1024 * 1024;

/** Mirrors the server allow-list so people get a quick answer. The server still decides. */
export const ALLOWED_EXTENSIONS: readonly string[] = [
  '.pdf',
  '.png',
  '.jpg',
  '.jpeg',
  '.docx',
  '.xlsx',
  '.txt',
  '.csv',
];

export interface FileLike {
  readonly name: string;
  readonly size: number;
}

/** Returns a message when the file would be refused, or null when it looks fine. */
export function checkFile(file: FileLike): string | null {
  const dot = file.name.lastIndexOf('.');
  const extension = dot > 0 ? file.name.slice(dot).toLowerCase() : '';

  if (!ALLOWED_EXTENSIONS.includes(extension)) {
    return `This file type is not allowed. Allowed: ${[...ALLOWED_EXTENSIONS].sort().join(', ')}.`;
  }
  if (file.size === 0) {
    return 'The file is empty.';
  }
  if (file.size > MAX_ATTACHMENT_BYTES) {
    return 'The file is larger than 5 MB.';
  }
  return null;
}

export function formatSize(bytes: number): string {
  if (bytes < 1024) {
    return `${bytes} B`;
  }
  if (bytes < 1024 * 1024) {
    return `${(bytes / 1024).toFixed(1)} KB`;
  }
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

/** A failed blob download carries its problem JSON inside a Blob, so read it before picking the message. */
export async function problemMessageFromBlob(error: unknown, fallback: string): Promise<string> {
  if (error instanceof HttpErrorResponse && error.error instanceof Blob) {
    try {
      const body: unknown = JSON.parse(await error.error.text());
      return problemMessage(new HttpErrorResponse({ status: error.status, error: body }), fallback);
    } catch {
      return problemMessage(new HttpErrorResponse({ status: error.status }), fallback);
    }
  }
  return problemMessage(error, fallback);
}

/** Hands the bytes to the browser as a download with the original file name. */
export function saveBlob(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = fileName;
  link.click();
  URL.revokeObjectURL(url);
}

/** Picks the readable reason out of the server's problem response. */
export function problemMessage(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 413) {
      return 'The file is larger than 5 MB.';
    }
    const body: unknown = error.error;
    if (typeof body === 'object' && body !== null && 'detail' in body) {
      const detail = (body as { detail: unknown }).detail;
      if (typeof detail === 'string' && detail.length > 0) {
        return detail;
      }
    }
  }
  return fallback;
}
