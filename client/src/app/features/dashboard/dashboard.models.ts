import { CarStatus } from '../../shared/ui/status-badge/car-status';

export interface StatusCount {
  readonly status: CarStatus;
  readonly count: number;
}

export interface QueueItem {
  readonly id: string;
  readonly number: string;
  readonly title: string;
  readonly status: CarStatus;
  readonly severity: string;
  readonly dueDate: string | null;
  readonly isOverdue: boolean;
}

export interface RecentActivity {
  readonly at: string;
  readonly userName: string;
  readonly carNumber: string;
  readonly action: string;
  readonly oldValue: string | null;
  readonly newValue: string | null;
}

export interface DashboardSummary {
  readonly openCars: number;
  readonly myQueue: number;
  readonly overdue: number;
  readonly awaitingVerification: number;
  readonly unreadNotifications: number;
  readonly byStatus: readonly StatusCount[];
  readonly myCars: readonly QueueItem[];
  readonly recent: readonly RecentActivity[];
}

/** One plain sentence for a history row, so the dashboard never shows raw action codes. */
export function describeActivity(item: RecentActivity): string {
  switch (item.action) {
    case 'StatusChanged':
      return `moved ${item.carNumber} from ${item.oldValue ?? '?'} to ${item.newValue ?? '?'}`;
    case 'OwnerChanged':
      return `assigned ${item.carNumber} to ${item.newValue ?? 'someone'}`;
    case 'Created':
      return `raised ${item.carNumber}`;
    default:
      return `updated ${item.carNumber} (${item.action})`;
  }
}
