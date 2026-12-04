import { HttpErrorResponse } from '@angular/common/http';
import { checkFile, formatSize, problemMessage } from './evidence-rules';

describe('checkFile', () => {
  it('accepts an allowed type under 5 MB', () => {
    expect(checkFile({ name: 'report.PDF', size: 1000 })).toBeNull();
  });

  it('refuses a type that is not on the list', () => {
    expect(checkFile({ name: 'program.exe', size: 1000 })).toContain('not allowed');
  });

  it('refuses a name with no extension', () => {
    expect(checkFile({ name: 'noextension', size: 1000 })).toContain('not allowed');
  });

  it('refuses a file over 5 MB but accepts exactly 5 MB', () => {
    expect(checkFile({ name: 'a.pdf', size: 5 * 1024 * 1024 })).toBeNull();
    expect(checkFile({ name: 'a.pdf', size: 5 * 1024 * 1024 + 1 })).toContain('5 MB');
  });

  it('refuses an empty file', () => {
    expect(checkFile({ name: 'a.pdf', size: 0 })).toContain('empty');
  });
});

describe('formatSize', () => {
  it('uses the right unit', () => {
    expect(formatSize(512)).toBe('512 B');
    expect(formatSize(2048)).toBe('2.0 KB');
    expect(formatSize(3 * 1024 * 1024)).toBe('3.0 MB');
  });
});

describe('problemMessage', () => {
  it('uses the detail of the server problem response', () => {
    const error = new HttpErrorResponse({ status: 400, error: { detail: 'The file is empty.' } });
    expect(problemMessage(error, 'fallback')).toBe('The file is empty.');
  });

  it('explains a request that was too large', () => {
    expect(problemMessage(new HttpErrorResponse({ status: 413 }), 'fallback')).toContain('5 MB');
  });

  it('falls back when there is nothing readable', () => {
    expect(problemMessage(new Error('x'), 'fallback')).toBe('fallback');
  });
});
