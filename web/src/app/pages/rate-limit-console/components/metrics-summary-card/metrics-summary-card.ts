import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-metrics-summary-card',
  templateUrl: './metrics-summary-card.html',
  styleUrl: './metrics-summary-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MetricsSummaryCard {
  readonly label = input.required<string>();
  readonly value = input.required<string>();
  readonly hint = input.required<string>();
}
