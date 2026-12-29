import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SimulatorCommand, SimulatorPath } from '../../models/simulator.models';

@Component({
  selector: 'app-simulator-form',
  imports: [ReactiveFormsModule],
  templateUrl: './simulator-form.html',
  styleUrl: './simulator-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SimulatorForm {
  readonly running = input(false);
  readonly start = output<SimulatorCommand>();

  readonly form = new FormGroup({
    apiKey: new FormControl('demo', { nonNullable: true, validators: [Validators.required] }),
    path: new FormControl<SimulatorPath>('/demo/ping', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    count: new FormControl(12, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1), Validators.max(50)],
    }),
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.start.emit(this.form.getRawValue());
  }
}
