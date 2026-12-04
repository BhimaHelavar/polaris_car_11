/** Only allows paths inside this app, so a crafted link cannot send people to another site after sign-in. */
export function safeReturnUrl(candidate: string | null): string {
  if (
    candidate &&
    candidate.startsWith('/') &&
    !candidate.startsWith('//') &&
    !candidate.includes('\\')
  ) {
    return candidate;
  }
  return '/dashboard';
}
