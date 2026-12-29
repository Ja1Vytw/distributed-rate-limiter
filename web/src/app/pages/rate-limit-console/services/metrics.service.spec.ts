import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { MetricsService } from './metrics.service';

describe('MetricsService', () => {
  let service: MetricsService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: GATEWAY_BASE_URL, useValue: 'http://localhost:5080' },
      ],
    });

    service = TestBed.inject(MetricsService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('loads the metrics summary from the gateway', async () => {
    const summaryPromise = firstValueFrom(service.loadSummary());
    http.expectOne('http://localhost:5080/api/metrics/summary').flush({
      allowed: 4,
      rejected: 1,
      failOpen: 2,
      redisAvailable: false,
    });

    const summary = await summaryPromise;
    expect(summary.failOpen).toBe(2);
    expect(summary.redisAvailable).toBe(false);
  });
});
