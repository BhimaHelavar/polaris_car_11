import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CAR_STATUSES } from '../../shared/ui/status-badge/car-status';
import { DashboardPage } from './dashboard.page';
import { DashboardSummary, describeActivity } from './dashboard.models';

const SUMMARY: DashboardSummary = {
  openCars: 3,
  myQueue: 2,
  overdue: 1,
  awaitingVerification: 1,
  unreadNotifications: 4,
  byStatus: CAR_STATUSES.map((status, index) => ({ status, count: index === 2 ? 2 : 0 })),
  myCars: [
    {
      id: 'c1',
      number: 'CAR-0007',
      title: 'Seal failure',
      status: 'RootCauseAnalysis',
      severity: 'Major',
      dueDate: '2026-12-01',
      isOverdue: true,
    },
  ],
  recent: [
    {
      at: '2026-12-04T08:00:00Z',
      userName: 'Dev Menon',
      carNumber: 'CAR-0007',
      action: 'StatusChanged',
      oldValue: 'Containment',
      newValue: 'RootCauseAnalysis',
    },
  ],
};

describe('DashboardPage', () => {
  function setup(): { fixture: ComponentFixture<DashboardPage>; http: HttpTestingController } {
    TestBed.configureTestingModule({
      imports: [DashboardPage],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(DashboardPage);
    fixture.detectChanges();
    return { fixture, http: TestBed.inject(HttpTestingController) };
  }

  it('shows the key numbers, my CARs and recent activity as text', async () => {
    const { fixture, http } = setup();
    http.expectOne('/api/v1/dashboard').flush(SUMMARY);
    await fixture.whenStable();
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Open CARs');
    expect(text).toContain('Unread notifications');
    expect(text).toContain('CAR-0007');
    expect(text).toContain('Root cause analysis');
    expect(text).toContain('(overdue)');
    expect(text).toContain('Dev Menon');
  });

  it('shows an error message when the dashboard cannot be loaded', async () => {
    const { fixture, http } = setup();
    http.expectOne('/api/v1/dashboard').flush('nope', { status: 500, statusText: 'Server Error' });
    await fixture.whenStable();
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('could not be loaded');
  });

  it('describes a status change in plain words', () => {
    expect(describeActivity(SUMMARY.recent[0])).toBe(
      'moved CAR-0007 from Containment to RootCauseAnalysis',
    );
  });
});
