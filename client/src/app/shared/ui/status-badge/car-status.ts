export const CAR_STATUSES = [
  'Draft',
  'Open',
  'Containment',
  'RootCauseAnalysis',
  'CorrectiveAction',
  'Verification',
  'Closed',
  'Cancelled',
] as const;

export type CarStatus = (typeof CAR_STATUSES)[number];

const LABELS: Record<CarStatus, string> = {
  Draft: 'Draft',
  Open: 'Open',
  Containment: 'Containment',
  RootCauseAnalysis: 'Root cause analysis',
  CorrectiveAction: 'Corrective action',
  Verification: 'Verification',
  Closed: 'Closed',
  Cancelled: 'Cancelled',
};

export function statusLabel(status: CarStatus): string {
  return LABELS[status];
}
