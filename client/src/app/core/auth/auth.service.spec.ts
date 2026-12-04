import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let http: HttpTestingController;
  let auth: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    auth = TestBed.inject(AuthService);
  });

  it('is signed out until the user is loaded', () => {
    expect(auth.isSignedIn()).toBeFalse();
  });

  it('stores the user returned by /me', async () => {
    const loading = auth.load();
    http.expectOne('/api/v1/me').flush({ id: '1', name: 'Asha', roles: ['Car.Owner'] });
    await loading;

    expect(auth.isSignedIn()).toBeTrue();
    expect(auth.hasRole('Car.Owner')).toBeTrue();
    expect(auth.hasRole('Car.Approver')).toBeFalse();
  });

  it('stays signed out when /me answers 401', async () => {
    const loading = auth.load();
    http.expectOne('/api/v1/me').flush(null, { status: 401, statusText: 'Unauthorized' });
    await loading;

    expect(auth.isSignedIn()).toBeFalse();
  });
});
