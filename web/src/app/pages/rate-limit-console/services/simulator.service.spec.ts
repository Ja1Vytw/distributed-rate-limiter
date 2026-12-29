import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { SimulatorService } from './simulator.service';

describe('SimulatorService', () => {
  let service: SimulatorService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: GATEWAY_BASE_URL, useValue: 'http://localhost:5080' },
      ],
    });

    service = TestBed.inject(SimulatorService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('summarizes allowed and rejected gateway responses', async () => {
    const summaryPromise = firstValueFrom(
      service.run({ apiKey: 'demo', path: '/demo/ping', count: 2 }),
    );

    const first = http.expectOne('http://localhost:5080/demo/ping');
    expect(first.request.headers.get('X-Api-Key')).toBe('demo');
    first.flush(
      { message: 'pong' },
      {
        headers: {
          'X-RateLimit-Limit': '10',
          'X-RateLimit-Remaining': '9',
        },
      },
    );

    await Promise.resolve();

    http.expectOne('http://localhost:5080/demo/ping').flush(
      { error: 'rate_limit_exceeded' },
      {
        status: 429,
        statusText: 'Too Many Requests',
        headers: {
          'Retry-After': '4',
          'X-RateLimit-Limit': '10',
          'X-RateLimit-Remaining': '0',
        },
      },
    );

    const summary = await summaryPromise;
    expect(summary.allowed).toBe(1);
    expect(summary.rejected).toBe(1);
    expect(summary.attempts[1].retryAfter).toBe('4');
  });
});
