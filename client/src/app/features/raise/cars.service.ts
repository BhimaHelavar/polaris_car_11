import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CarBody, CarDetails, CarListItem } from './raise.models';

@Injectable({ providedIn: 'root' })
export class CarsService {
  private readonly http = inject(HttpClient);

  list(filter: { status: string; search: string; mine: boolean }): Promise<CarListItem[]> {
    let params = new HttpParams();
    if (filter.status) params = params.set('status', filter.status);
    if (filter.search.trim()) params = params.set('search', filter.search.trim());
    if (filter.mine) params = params.set('mine', 'true');
    return firstValueFrom(this.http.get<CarListItem[]>('/api/v1/cars', { params }));
  }

  get(id: string): Promise<CarDetails> {
    return firstValueFrom(this.http.get<CarDetails>(`/api/v1/cars/${id}`));
  }

  create(body: CarBody): Promise<{ id: string; number: string }> {
    return firstValueFrom(this.http.post<{ id: string; number: string }>('/api/v1/cars', body));
  }

  update(id: string, body: CarBody): Promise<{ id: string }> {
    return firstValueFrom(this.http.put<{ id: string }>(`/api/v1/cars/${id}`, body));
  }
}
