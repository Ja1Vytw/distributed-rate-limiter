import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { DialogWrapper } from '../../../../shared/dialog-wrapper/dialog-wrapper';
import { PolicyEditForm } from '../../components/policy-edit-form/policy-edit-form';
import { PolicyTable } from '../../components/policy-table/policy-table';
import { PolicyDto, UpdatePolicyRequest } from '../../models/policy.models';
import { PolicyRequestError, PolicyService } from '../../services/policy.service';

@Component({
  selector: 'app-policies-page',
  imports: [DialogWrapper, PolicyEditForm, PolicyTable],
  templateUrl: './policies-page.html',
  styleUrl: './policies-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PoliciesPage {
  private readonly policyService = inject(PolicyService);

  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly error = signal<string | null>(null);
  readonly policies = signal<PolicyDto[]>([]);
  readonly selectedPolicy = signal<PolicyDto | null>(null);
  readonly dialogOpen = signal(false);

  constructor() {
    void this.reload();
  }

  async reload(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const policies = await firstValueFrom(this.policyService.list());
      this.policies.set(policies);
    } catch (error) {
      this.policies.set([]);
      this.error.set(this.messageFrom(error));
    } finally {
      this.loading.set(false);
    }
  }

  openEditor(policy: PolicyDto): void {
    this.selectedPolicy.set(policy);
    this.dialogOpen.set(true);
  }

  closeEditor(): void {
    this.dialogOpen.set(false);
    this.selectedPolicy.set(null);
  }

  onDialogVisibleChange(visible: boolean): void {
    if (!visible) {
      this.closeEditor();
    }
  }

  async savePolicy(request: UpdatePolicyRequest): Promise<void> {
    const selected = this.selectedPolicy();
    if (!selected) {
      return;
    }

    this.saving.set(true);
    this.error.set(null);

    try {
      await firstValueFrom(this.policyService.update(selected.id, request));
      this.closeEditor();
      await this.reload();
    } catch (error) {
      this.error.set(this.messageFrom(error));
    } finally {
      this.saving.set(false);
    }
  }

  private messageFrom(error: unknown): string {
    if (error instanceof PolicyRequestError) {
      return error.message;
    }

    return 'Não foi possível concluir a operação de políticas.';
  }
}
