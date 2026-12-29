import { TestBed } from '@angular/core/testing';
import { DialogWrapper } from './dialog-wrapper';

describe('DialogWrapper', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DialogWrapper],
    }).compileComponents();
  });

  it('renders the title when visible', async () => {
    const fixture = TestBed.createComponent(DialogWrapper);
    fixture.componentRef.setInput('title', 'Editar política');
    fixture.componentRef.setInput('visible', true);
    fixture.detectChanges();
    await fixture.whenStable();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Editar política');
    expect(compiled.querySelector('[role="dialog"]')).toBeTruthy();
  });

  it('emits close when the close button is pressed', async () => {
    const fixture = TestBed.createComponent(DialogWrapper);
    fixture.componentRef.setInput('title', 'Editar política');
    fixture.componentRef.setInput('visible', true);
    fixture.detectChanges();
    await fixture.whenStable();

    const closed: boolean[] = [];
    fixture.componentInstance.visibleChange.subscribe((value) => closed.push(value));

    const button = (fixture.nativeElement as HTMLElement).querySelector(
      '.dialog-wrapper__close',
    ) as HTMLButtonElement;
    button.click();

    expect(closed).toEqual([false]);
  });
});
