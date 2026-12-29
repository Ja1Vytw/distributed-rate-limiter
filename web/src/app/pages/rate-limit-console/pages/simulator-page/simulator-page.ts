import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { SimulatorForm } from '../../components/simulator-form/simulator-form';
import { SimulatorResults } from '../../components/simulator-results/simulator-results';
import { SimulatorCommand, SimulatorSummary } from '../../models/simulator.models';
import { SimulatorService } from '../../services/simulator.service';

@Component({
  selector: 'app-simulator-page',
  imports: [SimulatorForm, SimulatorResults],
  templateUrl: './simulator-page.html',
  styleUrl: './simulator-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SimulatorPage {
  private readonly simulatorService = inject(SimulatorService);

  readonly running = signal(false);
  readonly error = signal<string | null>(null);
  readonly summary = signal<SimulatorSummary | null>(null);

  async run(command: SimulatorCommand): Promise<void> {
    this.running.set(true);
    this.error.set(null);

    try {
      const summary = await firstValueFrom(this.simulatorService.run(command));
      this.summary.set(summary);
    } catch {
      this.error.set('Não foi possível disparar o tráfego pelo Gateway.');
    } finally {
      this.running.set(false);
    }
  }
}
