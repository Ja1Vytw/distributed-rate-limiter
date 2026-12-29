import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { SimulatorSummary } from '../../models/simulator.models';

@Component({
  selector: 'app-simulator-results',
  templateUrl: './simulator-results.html',
  styleUrl: './simulator-results.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SimulatorResults {
  readonly summary = input.required<SimulatorSummary>();
}
