import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { PolicyDto } from '../../models/policy.models';

@Component({
  selector: 'app-policy-table',
  templateUrl: './policy-table.html',
  styleUrl: './policy-table.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PolicyTable {
  readonly policies = input.required<PolicyDto[]>();
  readonly edit = output<PolicyDto>();
}
