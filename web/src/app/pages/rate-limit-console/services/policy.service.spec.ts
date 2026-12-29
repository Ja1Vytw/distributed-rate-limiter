import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { PolicyRequestError, PolicyService } from './policy.service';

describe('PolicyService', () => {
  let service: PolicyService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: GATEWAY_BASE_URL, useValue: 'http://localhost:5080' },
      ],
    });

    service = TestBed.inject(PolicyService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('lists policies from the gateway', async () => {
    const listPromise = firstValueFrom(service.list());
    http.expectOne('http://localhost:5080/api/policies').flush([
      {
        id: 'demo-default',
        clientId: 'demo',
        routePattern: '/demo/*',
        algorithm: 'TokenBucket',
        limit: 10,
        windowSeconds: 10,
      },
    ]);

    const policies = await listPromise;
    expect(policies[0].id).toBe('demo-default');
  });

  it('maps redis unavailability to a readable error', async () => {
    const listPromise = firstValueFrom(service.list());
    http.expectOne('http://localhost:5080/api/policies').flush(
      { error: 'redis_unavailable' },
      { status: 503, statusText: 'Unavailable' },
    );

    await expect(listPromise).rejects.toBeInstanceOf(PolicyRequestError);
  });
});
