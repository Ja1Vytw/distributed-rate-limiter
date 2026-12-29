import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, forkJoin, map, of } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import {
  AdminHealthResponse,
  DemoHealthResponse,
  GatewayHealthResponse,
  OverviewHealthView,
  ServiceHealthStatus,
  ServiceHealthView,
} from '../models/health.models';

@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(GATEWAY_BASE_URL);

  loadOverview(): Observable<OverviewHealthView> {
    return forkJoin({
      gateway: this.readHealth<GatewayHealthResponse>('/health'),
      admin: this.readHealth<AdminHealthResponse>('/admin/health'),
      demo: this.readHealth<DemoHealthResponse>('/demo-backend/health'),
    }).pipe(map((responses) => this.toOverview(responses)));
  }

  private readHealth<T>(path: string): Observable<T | null> {
    return this.http.get<T>(`${this.baseUrl}${path}`).pipe(catchError(() => of(null)));
  }

  private toOverview(responses: {
    gateway: GatewayHealthResponse | null;
    admin: AdminHealthResponse | null;
    demo: DemoHealthResponse | null;
  }): OverviewHealthView {
    return {
      loadedAt: new Date().toISOString(),
      services: [
        this.toGatewayView(responses.gateway),
        this.toAdminView(responses.admin),
        this.toDemoView(responses.demo),
      ],
    };
  }

  private toGatewayView(response: GatewayHealthResponse | null): ServiceHealthView {
    return this.toView(
      'gateway',
      'Gateway',
      response,
      response?.redisAvailable ?? null,
      response?.redisAvailable === false
        ? 'Redis indisponível. O Gateway está em fail-open.'
        : 'Ponto de entrada público do rate limiter.',
    );
  }

  private toAdminView(response: AdminHealthResponse | null): ServiceHealthView {
    return this.toView(
      'admin',
      'Admin API',
      response,
      response?.redisAvailable ?? null,
      response?.redisAvailable === false
        ? 'Políticas e métricas administrativas dependem do Redis.'
        : 'Gestão de políticas e resumo de métricas.',
    );
  }

  private toDemoView(response: DemoHealthResponse | null): ServiceHealthView {
    return this.toView(
      'demo',
      'Demo Backend',
      response,
      null,
      'API de exemplo protegida pelo Gateway.',
    );
  }

  private toView(
    id: string,
    name: string,
    response: { status: string; service: string } | null,
    redisAvailable: boolean | null,
    detail: string,
  ): ServiceHealthView {
    if (!response) {
      return {
        id,
        name,
        status: 'unavailable',
        redisAvailable,
        detail: 'Serviço não respondeu pelo Gateway.',
      };
    }

    return {
      id,
      name,
      status: this.normalizeStatus(response.status),
      redisAvailable,
      detail,
    };
  }

  private normalizeStatus(status: string): ServiceHealthStatus {
    if (status === 'healthy' || status === 'degraded') {
      return status;
    }

    return 'unavailable';
  }
}
