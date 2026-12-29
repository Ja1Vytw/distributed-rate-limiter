import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { GATEWAY_BASE_URL } from '../../../../core/config/gateway-url.token';
import { OverviewPage } from './overview-page';

describe('OverviewPage', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OverviewPage],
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

  it('renders health cards after the gateway responses arrive', async () => {
    const fixture = TestBed.createComponent(OverviewPage);
    fixture.detectChanges();

    http.expectOne('http://localhost:5080/health').flush({
      status: 'healthy',
      service: 'gateway',
      redisAvailable: true,
    });
    http.expectOne('http://localhost:5080/admin/health').flush({
      status: 'healthy',
      service: 'admin-api',
      redisAvailable: true,
    });
    http.expectOne('http://localhost:5080/demo-backend/health').flush({
      status: 'healthy',
      service: 'demo-backend',
    });

    await fixture.whenStable();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelectorAll('app-health-card').length).toBe(3);
    expect(compiled.textContent).toContain('Gateway');
  });
});
