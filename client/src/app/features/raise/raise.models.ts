import { CarStatus } from '../../shared/ui/status-badge/car-status';

export const SEVERITIES = ['Minor', 'Major', 'Critical'] as const;
export type Severity = (typeof SEVERITIES)[number];

export interface CarListItem {
  readonly id: string;
  readonly number: string;
  readonly title: string;
  readonly status: CarStatus;
  readonly severity: Severity;
  readonly dueDate: string | null;
  readonly createdAt: string;
}

export interface CarDetails extends CarListItem {
  readonly description: string;
  readonly initiatorName: string;
  readonly ownerName: string | null;
  readonly canEdit: boolean;
}

export interface CarBody {
  readonly title: string;
  readonly description: string;
  readonly severity: Severity;
  readonly dueDate: string | null;
}

/** The server's plain-language message for a refused request, or a fallback. */
export function problemMessage(failure: unknown, fallback: string): string {
  const detail = (failure as { error?: { detail?: string } } | null)?.error?.detail;
  return detail ?? fallback;
}
