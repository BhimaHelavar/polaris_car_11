import { Routes } from '@angular/router';
import { CarDetailPage } from './car-detail.page';
import { NewCarPage } from './new-car.page';
import { RaisePage } from './raise.page';

export const RAISE_ROUTES: Routes = [
  { path: '', component: RaisePage },
  { path: 'new', component: NewCarPage },
  { path: ':id', component: CarDetailPage },
];
