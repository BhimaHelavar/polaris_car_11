import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from './auth.service';

describe('authGuard', () => {
  const run = (): boolean | UrlTree | unknown =>
    TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, { url: '/workflow' } as RouterStateSnapshot),
    );

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('sends a signed-out visitor to login and remembers where they were going', () => {
    const result = run() as UrlTree;

    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login?returnUrl=%2Fworkflow');
  });

  it('lets a signed-in user through', async () => {
    const loading = TestBed.inject(AuthService).load();
    TestBed.inject(HttpTestingController)
      .expectOne('/api/v1/me')
      .flush({ id: '1', displayName: 'Asha Rao', role: 'Car.Initiator' });
    await loading;

    expect(run()).toBeTrue();
  });
});
