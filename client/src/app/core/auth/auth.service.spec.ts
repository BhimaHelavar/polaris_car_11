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
    http.expectOne('/api/v1/me').flush({ id: '1', displayName: 'Omar Khan', role: 'Car.Owner' });
    await loading;

    expect(auth.isSignedIn()).toBeTrue();
    expect(auth.user()?.displayName).toBe('Omar Khan');
  });

  it('stays signed out when /me answers 401', async () => {
    const loading = auth.load();
    http.expectOne('/api/v1/me').flush(null, { status: 401, statusText: 'Unauthorized' });
    await loading;

    expect(auth.isSignedIn()).toBeFalse();
  });

  it('treats a higher role as including a lower one', async () => {
    const loading = auth.load();
    http
      .expectOne('/api/v1/me')
      .flush({ id: '1', displayName: 'Priya Nair', role: 'Car.Approver' });
    await loading;

    expect(auth.hasRole('Car.Owner')).toBeTrue();
    expect(auth.hasRole('Car.Approver')).toBeTrue();
  });

  it('gives a user with no role no permissions', async () => {
    const loading = auth.load();
    http.expectOne('/api/v1/me').flush({ id: '1', displayName: 'Noel Das', role: '' });
    await loading;

    expect(auth.hasRole('Car.Initiator')).toBeFalse();
  });

  it('signs in by posting the credentials and keeping the returned user', async () => {
    const signingIn = auth.signIn('asha.initiator', 'secret');
    const request = http.expectOne('/auth/login');
    expect(request.request.body).toEqual({ userName: 'asha.initiator', password: 'secret' });
    request.flush({ id: '1', displayName: 'Asha Rao', role: 'Car.Initiator' });
    await signingIn;

    expect(auth.user()?.displayName).toBe('Asha Rao');
  });

  it('signs out locally even when the server call fails', async () => {
    const loading = auth.load();
    http.expectOne('/api/v1/me').flush({ id: '1', displayName: 'Asha Rao', role: 'Car.Initiator' });
    await loading;

    const signingOut = auth.signOut().catch(() => undefined);
    http.expectOne('/auth/logout').flush(null, { status: 500, statusText: 'Server Error' });
    await signingOut;

    expect(auth.isSignedIn()).toBeFalse();
  });
});
