import { Routes } from '@angular/router';
import { RaisePage } from './raise.page';
import { CarDetailPage } from './car-detail.page';

export const RAISE_ROUTES: Routes = [
  { path: '', component: RaisePage },
  { path: ':id', component: CarDetailPage },
];
