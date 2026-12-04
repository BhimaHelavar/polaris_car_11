import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { NewCarPage } from './new-car.page';
import { RaisePage } from './raise.page';

const ROW = {
  id: 'c1',
  number: 'CAR-0007',
  title: 'Seal failure',
  status: 'Open',
  severity: 'Major',
  dueDate: '2026-12-18',
  createdAt: '2026-12-01T00:00:00Z',
};

describe('Raise pages', () => {
  function setup<T>(component: new () => T): {
    fixture: ComponentFixture<T>;
    http: HttpTestingController;
    el: HTMLElement;
  } {
    TestBed.configureTestingModule({
      imports: [component],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(component);
    fixture.detectChanges();
    return {
      fixture,
      http: TestBed.inject(HttpTestingController),
      el: fixture.nativeElement as HTMLElement,
    };
  }

  it('lists the CARs the server returns', async () => {
    const { fixture, http, el } = setup(RaisePage);
    http.expectOne('/api/v1/cars').flush([ROW]);
    await fixture.whenStable();
    fixture.detectChanges();

    expect(el.textContent).toContain('CAR-0007');
    expect(el.textContent).toContain('Seal failure');
  });

  it('says so when nothing matches', async () => {
    const { fixture, http, el } = setup(RaisePage);
    http.expectOne('/api/v1/cars').flush([]);
    await fixture.whenStable();
    fixture.detectChanges();

    expect(el.textContent).toContain('No CARs match');
  });

  it('sends the status filter to the server', async () => {
    const { fixture, http, el } = setup(RaisePage);
    http.expectOne('/api/v1/cars').flush([]);
    await fixture.whenStable();

    const select = el.querySelector('select')!;
    select.value = 'Closed';
    select.dispatchEvent(new Event('change'));
    http
      .expectOne((r) => r.url === '/api/v1/cars' && r.params.get('status') === 'Closed')
      .flush([]);

    expect(true).toBeTrue();
  });

  it('does not call the server until the form is valid, then opens the new CAR', async () => {
    const { fixture, http, el } = setup(NewCarPage);
    const navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);

    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    http.expectNone('/api/v1/cars');

    const set = (selector: string, value: string): void => {
      const control = el.querySelector<HTMLInputElement>(selector)!;
      control.value = value;
      control.dispatchEvent(new Event('input'));
    };
    set('input[formControlName="title"]', 'Seal failure');
    set('textarea[formControlName="description"]', 'Cracked');
    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    const request = http.expectOne('/api/v1/cars');
    expect(request.request.body.title).toBe('Seal failure');
    request.flush({ id: 'new-id', number: 'CAR-0008' });
    await fixture.whenStable();

    expect(navigate).toHaveBeenCalledWith(['/cars', 'new-id']);
  });
});
