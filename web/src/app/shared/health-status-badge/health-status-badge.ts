import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { ServiceHealthStatus } from './health-status.model';

@Component({
  selector: 'app-health-status-badge',
  templateUrl: './health-status-badge.html',
  styleUrl: './health-status-badge.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HealthStatusBadge {
  readonly status = input.required<ServiceHealthStatus>();

  label(): string {
    switch (this.status()) {
      case 'healthy':
        return 'Saudável';
      case 'degraded':
        return 'Degradado';
      default:
        return 'Indisponível';
    }
  }
}
