import { safeReturnUrl } from './return-url';

describe('safeReturnUrl', () => {
  it('keeps a path inside the app', () => {
    expect(safeReturnUrl('/workflow')).toBe('/workflow');
  });

  it('falls back to the CAR list when nothing was asked for', () => {
    expect(safeReturnUrl(null)).toBe('/dashboard');
  });

  it('refuses addresses that leave the app', () => {
    expect(safeReturnUrl('https://evil.example')).toBe('/dashboard');
    expect(safeReturnUrl('//evil.example')).toBe('/dashboard');
    expect(safeReturnUrl('/\\evil.example')).toBe('/dashboard');
  });
});
