import { TestBed } from '@angular/core/testing';
import { StatusBadge } from './status-badge';

describe('StatusBadge', () => {
  it('shows the status as readable text', () => {
    const fixture = TestBed.createComponent(StatusBadge);
    fixture.componentRef.setInput('status', 'RootCauseAnalysis');
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Root cause analysis');
  });
});
