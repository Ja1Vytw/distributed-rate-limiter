import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SimulatorCommand } from '../../models/simulator.models';
import { SimulatorForm } from './simulator-form';

describe('SimulatorForm', () => {
  let fixture: ComponentFixture<SimulatorForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SimulatorForm],
    }).compileComponents();

    fixture = TestBed.createComponent(SimulatorForm);
    fixture.detectChanges();
  });

  it('renders the default demo traffic command', () => {
    const apiKey = fixture.nativeElement.querySelector('input[name="apiKey"]') as HTMLInputElement;
    const count = fixture.nativeElement.querySelector('input[name="count"]') as HTMLInputElement;

    expect(apiKey.value).toBe('demo');
    expect(count.value).toBe('12');
  });

  it('emits the form command on submit', () => {
    const emitted: SimulatorCommand[] = [];
    fixture.componentInstance.start.subscribe((command) => emitted.push(command));

    const form = fixture.nativeElement.querySelector('form') as HTMLFormElement;
    form.dispatchEvent(new Event('submit'));
    fixture.detectChanges();

    expect(emitted).toEqual([{ apiKey: 'demo', path: '/demo/ping', count: 12 }]);
  });
});
