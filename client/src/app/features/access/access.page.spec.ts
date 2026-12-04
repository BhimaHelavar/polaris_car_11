import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { AccessPage } from './access.page';

describe('AccessPage', () => {
  function setup(): {
    fixture: ComponentFixture<AccessPage>;
    http: HttpTestingController;
    el: HTMLElement;
  } {
    TestBed.configureTestingModule({
      imports: [AccessPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(AccessPage);
    fixture.detectChanges();
    return {
      fixture,
      http: TestBed.inject(HttpTestingController),
      el: fixture.nativeElement as HTMLElement,
    };
  }

  function type(el: HTMLElement, name: string, value: string): void {
    const input = el.querySelector<HTMLInputElement>(`input[formControlName="${name}"]`)!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  it('does not call the server until both fields are filled', () => {
    const { fixture, http, el } = setup();

    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    fixture.detectChanges();

    http.expectNone('/auth/login');
  });

  it('signs in and moves on to the CAR list', async () => {
    const { fixture, http, el } = setup();
    const navigate = spyOn(TestBed.inject(Router), 'navigateByUrl').and.resolveTo(true);

    type(el, 'userName', 'asha.initiator');
    type(el, 'password', 'secret');
    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    http
      .expectOne('/auth/login')
      .flush({ id: '1', displayName: 'Asha Rao', role: 'Car.Initiator' });
    await fixture.whenStable();

    expect(navigate).toHaveBeenCalledWith('/dashboard');
  });

  it('shows the server message when sign-in is refused', async () => {
    const { fixture, http, el } = setup();

    type(el, 'userName', 'asha.initiator');
    type(el, 'password', 'wrong');
    el.querySelector('form')!.dispatchEvent(new Event('submit'));
    http
      .expectOne('/auth/login')
      .flush(
        { detail: 'Invalid user name or password.' },
        { status: 401, statusText: 'Unauthorized' },
      );
    await fixture.whenStable();
    fixture.detectChanges();

    expect(el.querySelector('[role="alert"]')?.textContent).toContain(
      'Invalid user name or password.',
    );
  });
});
