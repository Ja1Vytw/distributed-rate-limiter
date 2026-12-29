import { ServiceHealthStatus } from '../../../shared/health-status-badge/health-status.model';

export type { ServiceHealthStatus };

export interface GatewayHealthResponse {
  status: string;
  service: string;
  redisAvailable: boolean;
}

export interface AdminHealthResponse {
  status: string;
  service: string;
  redisAvailable: boolean;
}

export interface DemoHealthResponse {
  status: string;
  service: string;
}

export interface ServiceHealthView {
  id: string;
  name: string;
  status: ServiceHealthStatus;
  redisAvailable: boolean | null;
  detail: string;
}

export interface OverviewHealthView {
  services: ServiceHealthView[];
  loadedAt: string;
}
