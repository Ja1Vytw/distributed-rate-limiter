import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { MetricsSummaryCard } from '../../components/metrics-summary-card/metrics-summary-card';
import { MetricsSummaryDto } from '../../models/metrics.models';
import { MetricsRequestError, MetricsService } from '../../services/metrics.service';

@Component({
  selector: 'app-metrics-page',
  imports: [MetricsSummaryCard],
  templateUrl: './metrics-page.html',
  styleUrl: './metrics-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetricsPage {
  private readonly metricsService = inject(MetricsService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly summary = signal<MetricsSummaryDto | null>(null);

  constructor() {
    void this.reload();
  }

  async reload(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const summary = await firstValueFrom(this.metricsService.loadSummary());
      this.summary.set(summary);
    } catch (error) {
      this.summary.set(null);
      this.error.set(this.messageFrom(error));
    } finally {
      this.loading.set(false);
    }
  }

  redisLabel(summary: MetricsSummaryDto): string {
    return summary.redisAvailable ? 'Disponível' : 'Indisponível';
  }

  private messageFrom(error: unknown): string {
    if (error instanceof MetricsRequestError) {
      return error.message;
    }

    return 'Não foi possível carregar o resumo de métricas.';
  }
}
