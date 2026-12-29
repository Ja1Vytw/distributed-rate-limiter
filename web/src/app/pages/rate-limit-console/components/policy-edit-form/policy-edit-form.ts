import { ChangeDetectionStrategy, Component, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { PolicyDto, RateLimitAlgorithmName, UpdatePolicyRequest } from '../../models/policy.models';

@Component({
  selector: 'app-policy-edit-form',
  imports: [ReactiveFormsModule],
  templateUrl: './policy-edit-form.html',
  styleUrl: './policy-edit-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PolicyEditForm {
  readonly policy = input.required<PolicyDto>();
  readonly saving = input(false);
  readonly save = output<UpdatePolicyRequest>();
  readonly cancel = output<void>();

  readonly form = new FormGroup({
    clientId: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    routePattern: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    algorithm: new FormControl<RateLimitAlgorithmName>('TokenBucket', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    limit: new FormControl(1, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)],
    }),
    windowSeconds: new FormControl(1, {
      nonNullable: true,
      validators: [Validators.required, Validators.min(1)],
    }),
  });

  constructor() {
    effect(() => {
      const policy = this.policy();
      this.form.setValue({
        clientId: policy.clientId,
        routePattern: policy.routePattern,
        algorithm: policy.algorithm,
        limit: policy.limit,
        windowSeconds: policy.windowSeconds,
      });
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.save.emit(this.form.getRawValue());
  }
}
