import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { HealthService } from './health.service';

describe('HealthService', () => {
  let service: HealthService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: GATEWAY_BASE_URL, useValue: 'http://localhost:5080' },
      ],
    });

    service = TestBed.inject(HealthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('maps gateway, admin and demo health into overview cards', async () => {
    const overviewPromise = firstValueFrom(service.loadOverview());

    http.expectOne('http://localhost:5080/health').flush({
      status: 'degraded',
      service: 'gateway',
      redisAvailable: false,
    });
    http.expectOne('http://localhost:5080/admin/health').flush({
      status: 'degraded',
      service: 'admin-api',
      redisAvailable: false,
    });
    http.expectOne('http://localhost:5080/demo-backend/health').flush({
      status: 'healthy',
      service: 'demo-backend',
    });

    const overview = await overviewPromise;
    expect(overview.services.map((item) => item.status)).toEqual([
      'degraded',
      'degraded',
      'healthy',
    ]);
  });

  it('marks a service unavailable when the gateway call fails', async () => {
    const overviewPromise = firstValueFrom(service.loadOverview());

    http.expectOne('http://localhost:5080/health').flush('down', {
      status: 503,
      statusText: 'Unavailable',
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

    const overview = await overviewPromise;
    expect(overview.services[0].status).toBe('unavailable');
  });
});
