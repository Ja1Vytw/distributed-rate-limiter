import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { GATEWAY_BASE_URL } from '../../../../core/config/gateway-url.token';
import { PoliciesPage } from './policies-page';

describe('PoliciesPage', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PoliciesPage],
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

  it('shows the redis unavailable message when listing fails', async () => {
    const fixture = TestBed.createComponent(PoliciesPage);
    fixture.detectChanges();

    http.expectOne('http://localhost:5080/api/policies').flush(
      { error: 'redis_unavailable' },
      { status: 503, statusText: 'Unavailable' },
    );

    await fixture.whenStable();
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Redis indisponível');
  });
});
