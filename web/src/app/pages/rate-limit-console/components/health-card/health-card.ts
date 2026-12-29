import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { HealthStatusBadge } from '../../../../shared/health-status-badge/health-status-badge';
import { ServiceHealthView } from '../../models/health.models';

@Component({
  selector: 'app-health-card',
  imports: [HealthStatusBadge],
  templateUrl: './health-card.html',
  styleUrl: './health-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HealthCard {
  readonly service = input.required<ServiceHealthView>();

  redisLabel(): string {
    const redisAvailable = this.service().redisAvailable;
    if (redisAvailable === null) {
      return 'Redis: não se aplica';
    }

    return redisAvailable ? 'Redis: disponível' : 'Redis: indisponível';
  }
}
