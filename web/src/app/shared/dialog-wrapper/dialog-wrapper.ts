import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  HostListener,
  effect,
  inject,
  input,
  output,
} from '@angular/core';

let dialogTitleSeq = 0;

@Component({
  selector: 'app-dialog-wrapper',
  templateUrl: './dialog-wrapper.html',
  styleUrl: './dialog-wrapper.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DialogWrapper {
  private readonly host = inject(ElementRef<HTMLElement>);

  readonly title = input.required<string>();
  readonly visible = input(false);
  readonly closeOnEscape = input(true);
  readonly closeOnBackdrop = input(false);
  readonly visibleChange = output<boolean>();

  readonly titleId = `dialog-wrapper-title-${++dialogTitleSeq}`;
  private previousFocus: HTMLElement | null = null;

  constructor() {
    effect(() => {
      if (this.visible()) {
        this.captureFocus();
        queueMicrotask(() => this.focusPanel());
        return;
      }

      this.restoreFocus();
    });
  }

  close(): void {
    this.visibleChange.emit(false);
  }

  onBackdropClick(): void {
    if (this.closeOnBackdrop()) {
      this.close();
    }
  }

  @HostListener('document:keydown', ['$event'])
  onKeydown(event: KeyboardEvent): void {
    if (!this.visible()) {
      return;
    }

    if (event.key === 'Escape' && this.closeOnEscape()) {
      event.preventDefault();
      this.close();
      return;
    }

    if (event.key === 'Tab') {
      this.trapFocus(event);
    }
  }

  private trapFocus(event: KeyboardEvent): void {
    const panel = this.host.nativeElement.querySelector('.dialog-wrapper__panel');
    if (!(panel instanceof HTMLElement)) {
      return;
    }

    const focusable = this.focusableElements(panel);
    if (focusable.length === 0) {
      event.preventDefault();
      panel.focus();
      return;
    }

    const first = focusable[0];
    const last = focusable[focusable.length - 1];
    const active = document.activeElement;

    if (event.shiftKey && active === first) {
      event.preventDefault();
      last.focus();
      return;
    }

    if (!event.shiftKey && active === last) {
      event.preventDefault();
      first.focus();
    }
  }

  private focusableElements(panel: HTMLElement): HTMLElement[] {
    const selector =
      'button:not([disabled]), [href], input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';
    return Array.from(panel.querySelectorAll<HTMLElement>(selector));
  }

  private captureFocus(): void {
    const active = document.activeElement;
    if (active instanceof HTMLElement && !this.host.nativeElement.contains(active)) {
      this.previousFocus = active;
    }
  }

  private restoreFocus(): void {
    this.previousFocus?.focus();
    this.previousFocus = null;
  }

  private focusPanel(): void {
    const panel = this.host.nativeElement.querySelector('.dialog-wrapper__panel');
    if (panel instanceof HTMLElement) {
      panel.focus();
    }
  }
}
