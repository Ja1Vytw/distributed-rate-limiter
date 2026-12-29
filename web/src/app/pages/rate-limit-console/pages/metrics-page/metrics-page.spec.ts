import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { GATEWAY_BASE_URL } from '../../../../core/config/gateway-url.token';
import { MetricsPage } from './metrics-page';

describe('MetricsPage', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MetricsPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: GATEWAY_BASE_URL, useValue: 'http://localhost:5080' },
      ],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('renders the summary cards after the gateway response arrives', async () => {
    const fixture = TestBed.createComponent(MetricsPage);
    fixture.detectChanges();

    http.expectOne('http://localhost:5080/api/metrics/summary').flush({
      allowed: 8,
      rejected: 3,
      failOpen: 1,
      redisAvailable: true,
    });

    await fixture.whenStable();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Permitidas');
    expect(compiled.textContent).toContain('8');
    expect(compiled.textContent).toContain('Disponível');
  });
});
