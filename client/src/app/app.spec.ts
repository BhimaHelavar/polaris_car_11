import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { App } from './app';
import { routes } from './app.routes';
import { AuthService } from './core/auth/auth.service';

describe('App', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('shows no navigation until someone is signed in', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('CAR');
    expect(text).not.toContain('Workflow');
  });

  it('shows navigation and the user name once signed in', async () => {
    const loading = TestBed.inject(AuthService).load();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/v1/me')
      .flush({ id: '1', displayName: 'Asha Rao', role: 'Car.Initiator' });
    await loading;

    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Workflow');
    expect(text).toContain('Asha Rao');
  });
});
