import { TestBed } from '@angular/core/testing';
import { HealthStatusBadge } from './health-status-badge';

describe('HealthStatusBadge', () => {
  it('renders the degraded label', async () => {
    await TestBed.configureTestingModule({
      imports: [HealthStatusBadge],
    }).compileComponents();

    const fixture = TestBed.createComponent(HealthStatusBadge);
    fixture.componentRef.setInput('status', 'degraded');
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Degradado');
  });
});
