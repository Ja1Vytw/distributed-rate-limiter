import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, throwError } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { MetricsSummaryDto } from '../models/metrics.models';

export class MetricsRequestError extends Error {
  constructor(
    message: string,
    readonly status: number,
  ) {
    super(message);
  }
}

@Injectable({ providedIn: 'root' })
export class MetricsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(GATEWAY_BASE_URL);

  loadSummary(): Observable<MetricsSummaryDto> {
    return this.http
      .get<MetricsSummaryDto>(`${this.baseUrl}/api/metrics/summary`)
      .pipe(catchError((error: HttpErrorResponse) => throwError(() => this.toError(error))));
  }

  private toError(error: HttpErrorResponse): MetricsRequestError {
    if (error.status === 0) {
      return new MetricsRequestError('Gateway indisponível para consultar métricas.', error.status);
    }

    return new MetricsRequestError('Não foi possível carregar o resumo de métricas.', error.status);
  }
}
