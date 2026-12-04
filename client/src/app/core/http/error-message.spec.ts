import { messageForStatus } from './error-message';

describe('messageForStatus', () => {
  it('explains a stale save (409)', () => {
    expect(messageForStatus(409)).toContain('Reload');
  });

  it('explains a forbidden action (403)', () => {
    expect(messageForStatus(403)).toContain('not allowed');
  });

  it('has no message for plain validation errors (400)', () => {
    expect(messageForStatus(400)).toBeNull();
  });

  it('uses a generic message for server errors', () => {
    expect(messageForStatus(500)).toContain('Something went wrong');
  });
});
