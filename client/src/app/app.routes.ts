import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export interface NavItem {
  readonly path: string;
  readonly label: string;
}

/** One lazy route per slice. A slice owner only edits files under features/<slice>. */
export const NAV_ITEMS: readonly NavItem[] = [
  { path: 'dashboard', label: 'Dashboard' },
  { path: 'cars', label: 'CARs' },
  { path: 'workflow', label: 'Workflow' },
  { path: 'evidence', label: 'Evidence' },
  { path: 'activity', label: 'Activity' },
];

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    path: 'login',
    loadChildren: () => import('./features/access/access.routes').then((m) => m.ACCESS_ROUTES),
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/dashboard/dashboard.routes').then((m) => m.DASHBOARD_ROUTES),
  },
  {
    path: 'cars',
    canActivate: [authGuard],
    loadChildren: () => import('./features/raise/raise.routes').then((m) => m.RAISE_ROUTES),
  },
  {
    path: 'workflow',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/workflow/workflow.routes').then((m) => m.WORKFLOW_ROUTES),
  },
  {
    path: 'evidence',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/evidence/evidence.routes').then((m) => m.EVIDENCE_ROUTES),
  },
  {
    path: 'activity',
    canActivate: [authGuard],
    loadChildren: () =>
      import('./features/activity/activity.routes').then((m) => m.ACTIVITY_ROUTES),
  },
  { path: '**', redirectTo: 'dashboard' },
];
