import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { EvidencePanel } from './evidence-panel';
import { AttachmentItem } from './evidence.service';

const CAR = '11111111-1111-1111-1111-111111111111';
const LIST_URL = `/api/v1/cars/${CAR}/attachments`;

const stored: AttachmentItem = {
  id: 'a1',
  carId: CAR,
  fileName: 'Audit report.pdf',
  contentType: 'application/pdf',
  sizeBytes: 2048,
  uploadedBy: 'asha',
  uploadedAt: '2026-12-04T08:00:00Z',
};

function setup(): {
  host: HTMLElement;
  http: HttpTestingController;
  detect: () => Promise<void>;
  choose: (file: File) => void;
} {
  TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  const fixture = TestBed.createComponent(EvidencePanel);
  fixture.componentRef.setInput('carId', CAR);
  const host = fixture.nativeElement as HTMLElement;
  const http = TestBed.inject(HttpTestingController);

  const detect = async (): Promise<void> => {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  };
  const choose = (file: File): void => {
    const input = host.querySelector<HTMLInputElement>('input[type=file]')!;
    const transfer = new DataTransfer();
    transfer.items.add(file);
    input.files = transfer.files;
    input.dispatchEvent(new Event('change'));
    fixture.detectChanges();
  };
  return { host, http, detect, choose };
}

describe('EvidencePanel', () => {
  it('lists the files already attached', async () => {
    const { host, http, detect } = setup();
    await detect();
    http.expectOne({ method: 'GET', url: LIST_URL }).flush([stored]);
    await detect();

    expect(host.textContent).toContain('Audit report.pdf');
    expect(host.textContent).toContain('2.0 KB');
    http.verify();
  });

  it('shows a message when nothing is attached', async () => {
    const { host, http, detect } = setup();
    await detect();
    http.expectOne(LIST_URL).flush([]);
    await detect();

    expect(host.textContent).toContain('No files are attached');
  });

  it('has an Attach button that stays disabled until a file is chosen', async () => {
    const { host, http, detect } = setup();
    await detect();
    http.expectOne(LIST_URL).flush([]);
    await detect();

    const button = host.querySelector<HTMLButtonElement>('button[type=submit]')!;
    expect(button.textContent).toContain('Attach');
    expect(button.disabled).toBeTrue();
  });

  it('posts the chosen file to the attachments endpoint, then reloads the list', async () => {
    const { host, http, detect, choose } = setup();
    await detect();
    http.expectOne(LIST_URL).flush([]);
    await detect();

    choose(new File(['%PDF-1.4'], 'Audit report.pdf', { type: 'application/pdf' }));
    host.querySelector<HTMLButtonElement>('button[type=submit]')!.click();

    const post = http.expectOne({ method: 'POST', url: LIST_URL });
    const body = post.request.body as FormData;
    expect((body.get('file') as File).name).toBe('Audit report.pdf');
    post.flush(stored);
    await detect();

    http.expectOne({ method: 'GET', url: LIST_URL }).flush([stored]);
    await detect();

    expect(host.textContent).toContain('Audit report.pdf was attached.');
    expect(host.querySelectorAll('tbody tr').length).toBe(1);
    http.verify();
  });

  it('shows the server reason when the upload is refused', async () => {
    const { host, http, detect, choose } = setup();
    await detect();
    http.expectOne(LIST_URL).flush([]);
    await detect();

    choose(new File(['%PDF-1.4'], 'late.pdf'));
    host.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    http.expectOne({ method: 'POST', url: LIST_URL }).flush(
      {
        title: 'evidence.car_locked',
        detail: 'This CAR is closed or cancelled, so files can no longer be added.',
      },
      { status: 409, statusText: 'Conflict' },
    );
    await detect();

    expect(host.textContent).toContain('closed or cancelled');
  });

  it('refuses a disallowed file in the browser without calling the server', async () => {
    const { host, http, detect, choose } = setup();
    await detect();
    http.expectOne(LIST_URL).flush([]);
    await detect();

    choose(new File(['MZ'], 'program.exe'));

    expect(host.textContent).toContain('not allowed');
    expect(host.querySelector<HTMLButtonElement>('button[type=submit]')!.disabled).toBeTrue();
    http.verify();
  });
});

describe('EvidencePanel download', () => {
  async function withOneFile(): Promise<ReturnType<typeof setup>> {
    const ctx = setup();
    await ctx.detect();
    ctx.http.expectOne(LIST_URL).flush([stored]);
    await ctx.detect();
    return ctx;
  }

  it('fetches the file from the download endpoint and saves it under its own name', async () => {
    const { host, http, detect } = await withOneFile();
    spyOn(URL, 'createObjectURL').and.returnValue('blob:test');
    spyOn(URL, 'revokeObjectURL');
    const clicked: HTMLAnchorElement[] = [];
    spyOn(HTMLAnchorElement.prototype, 'click').and.callFake(function (this: HTMLAnchorElement) {
      clicked.push(this);
    });

    const button = [...host.querySelectorAll<HTMLButtonElement>('tbody button')][0];
    expect(button.textContent).toContain('Download');
    button.click();

    const request = http.expectOne({ method: 'GET', url: '/api/v1/attachments/a1/file' });
    expect(request.request.responseType).toBe('blob');
    request.flush(new Blob(['%PDF-1.4']));
    await detect();

    expect(clicked.length).toBe(1);
    expect(clicked[0].download).toBe('Audit report.pdf');
    http.verify();
  });

  it('shows the server reason when the file cannot be downloaded', async () => {
    const { host, http, detect } = await withOneFile();

    host.querySelector<HTMLButtonElement>('tbody button')!.click();
    http.expectOne('/api/v1/attachments/a1/file').flush(
      new Blob([JSON.stringify({ detail: 'The file is no longer in storage.' })], {
        type: 'application/problem+json',
      }),
      { status: 404, statusText: 'Not Found' },
    );
    // Reading the error body out of the Blob is asynchronous, so wait for the message to appear.
    for (let i = 0; i < 50 && !host.textContent?.includes('no longer in storage'); i++) {
      await new Promise((resolve) => setTimeout(resolve, 10));
      await detect();
    }

    expect(host.textContent).toContain('no longer in storage');
  });
});

describe('EvidencePanel remove', () => {
  async function withOneFile(): Promise<ReturnType<typeof setup>> {
    const ctx = setup();
    await ctx.detect();
    ctx.http.expectOne(LIST_URL).flush([stored]);
    await ctx.detect();
    return ctx;
  }

  function button(host: HTMLElement, text: string): HTMLButtonElement {
    return [...host.querySelectorAll<HTMLButtonElement>('tbody button')].find((b) =>
      b.textContent?.includes(text),
    )!;
  }

  it('asks for confirmation first and does not call the server when cancelled', async () => {
    const { host, http, detect } = await withOneFile();

    button(host, 'Remove').click();
    await detect();
    expect(button(host, 'Confirm remove')).toBeTruthy();

    button(host, 'Cancel').click();
    await detect();

    expect(button(host, 'Remove')).toBeTruthy();
    http.verify();
  });

  it('deletes the file, reloads the list and tells the page something changed', async () => {
    const { host, http, detect } = await withOneFile();

    button(host, 'Remove').click();
    await detect();
    button(host, 'Confirm remove').click();

    http.expectOne({ method: 'DELETE', url: '/api/v1/attachments/a1' }).flush(null, {
      status: 204,
      statusText: 'No Content',
    });
    await detect();
    http.expectOne({ method: 'GET', url: LIST_URL }).flush([]);
    await detect();

    expect(host.textContent).toContain('Audit report.pdf was removed.');
    expect(host.textContent).toContain('No files are attached');
    http.verify();
  });

  it('shows the server reason when removal is refused', async () => {
    const { host, http, detect } = await withOneFile();

    button(host, 'Remove').click();
    await detect();
    button(host, 'Confirm remove').click();
    http
      .expectOne({ method: 'DELETE', url: '/api/v1/attachments/a1' })
      .flush(
        {
          title: 'evidence.car_locked',
          detail: 'This CAR is closed or cancelled, so files can no longer be removed.',
        },
        { status: 409, statusText: 'Conflict' },
      );
    await detect();

    expect(host.textContent).toContain('closed or cancelled');
    expect(host.textContent).toContain('Audit report.pdf');
  });
});
