import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PolicyDto, UpdatePolicyRequest } from '../../models/policy.models';
import { PolicyEditForm } from './policy-edit-form';

describe('PolicyEditForm', () => {
  let fixture: ComponentFixture<PolicyEditForm>;

  const policy: PolicyDto = {
    id: 'demo:/demo/*',
    clientId: 'demo',
    routePattern: '/demo/*',
    algorithm: 'TokenBucket',
    limit: 10,
    windowSeconds: 10,
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PolicyEditForm],
    }).compileComponents();

    fixture = TestBed.createComponent(PolicyEditForm);
    fixture.componentRef.setInput('policy', policy);
    fixture.detectChanges();
  });

  it('binds the selected policy into the form controls', () => {
    const clientId = fixture.nativeElement.querySelector('input[name="clientId"]') as HTMLInputElement;
    const limit = fixture.nativeElement.querySelector('input[name="limit"]') as HTMLInputElement;

    expect(clientId.value).toBe('demo');
    expect(limit.value).toBe('10');
  });

  it('emits the edited policy on submit', () => {
    const emitted: UpdatePolicyRequest[] = [];
    fixture.componentInstance.save.subscribe((request) => emitted.push(request));

    const form = fixture.nativeElement.querySelector('form') as HTMLFormElement;
    form.dispatchEvent(new Event('submit'));
    fixture.detectChanges();

    expect(emitted).toEqual([
      {
        clientId: 'demo',
        routePattern: '/demo/*',
        algorithm: 'TokenBucket',
        limit: 10,
        windowSeconds: 10,
      },
    ]);
  });
});
