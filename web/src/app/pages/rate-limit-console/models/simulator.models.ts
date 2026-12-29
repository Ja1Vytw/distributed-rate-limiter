export type SimulatorPath = '/demo/ping' | '/demo/orders';

export interface SimulatorCommand {
  apiKey: string;
  path: SimulatorPath;
  count: number;
}

export interface SimulatorAttempt {
  index: number;
  status: number;
  allowed: boolean;
  failOpen: boolean;
  limit: string | null;
  remaining: string | null;
  reset: string | null;
  retryAfter: string | null;
}

export interface SimulatorSummary {
  attempts: SimulatorAttempt[];
  allowed: number;
  rejected: number;
  failOpen: number;
}
