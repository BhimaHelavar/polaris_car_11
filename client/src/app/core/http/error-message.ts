/** Maps an HTTP status to one plain message. Pure, so it is easy to test. */
export function messageForStatus(status: number): string | null {
  switch (status) {
    case 403:
      return 'You are not allowed to do that.';
    case 409:
      return 'Someone else changed this CAR. Reload to see the latest version.';
    case 0:
      return 'The server cannot be reached.';
    default:
      return status >= 500 ? 'Something went wrong. Try again.' : null;
  }
}
