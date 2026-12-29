import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { HealthCard } from '../../components/health-card/health-card';
import { OverviewHealthView } from '../../models/health.models';
import { HealthService } from '../../services/health.service';

@Component({
  selector: 'app-overview-page',
  imports: [HealthCard],
  templateUrl: './overview-page.html',
  styleUrl: './overview-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OverviewPage {
  private readonly healthService = inject(HealthService);

  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly overview = signal<OverviewHealthView | null>(null);

  constructor() {
    void this.refresh();
  }

  async refresh(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const overview = await firstValueFrom(this.healthService.loadOverview());
      this.overview.set(overview);
    } catch {
      this.error.set('Não foi possível carregar a visão geral dos serviços.');
    } finally {
      this.loading.set(false);
    }
  }
}
