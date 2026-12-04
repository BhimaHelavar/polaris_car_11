import { Routes } from '@angular/router';

export interface NavItem {
  readonly path: string;
  readonly label: string;
}

/** One lazy route per slice. A slice owner only edits files under features/<slice>. */
export const NAV_ITEMS: readonly NavItem[] = [
  { path: 'cars', label: 'CARs' },
  { path: 'workflow', label: 'Workflow' },
  { path: 'evidence', label: 'Evidence' },
  { path: 'activity', label: 'Activity' },
];

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'cars' },
  {
    path: 'login',
    loadChildren: () => import('./features/access/access.routes').then((m) => m.ACCESS_ROUTES),
  },
  {
    path: 'cars',
    loadChildren: () => import('./features/raise/raise.routes').then((m) => m.RAISE_ROUTES),
  },
  {
    path: 'workflow',
    loadChildren: () =>
      import('./features/workflow/workflow.routes').then((m) => m.WORKFLOW_ROUTES),
  },
  {
    path: 'evidence',
    loadChildren: () =>
      import('./features/evidence/evidence.routes').then((m) => m.EVIDENCE_ROUTES),
  },
  {
    path: 'activity',
    loadChildren: () =>
      import('./features/activity/activity.routes').then((m) => m.ACTIVITY_ROUTES),
  },
  { path: '**', redirectTo: 'cars' },
];
