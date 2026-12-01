import {
  afterNextRender,
  Component,
  ElementRef,
  inject,
  input,
  OnDestroy,
} from '@angular/core';

@Component({
  selector: 'app-scroll-reveal',
  standalone: true,
  templateUrl: './scroll-reveal.html',
  styleUrl: './scroll-reveal.scss',
})
export class ScrollReveal implements OnDestroy {
  readonly delay = input(0);

  private readonly host = inject(ElementRef<HTMLElement>);
  private observer?: IntersectionObserver;

  constructor() {
    afterNextRender(() => {
      const el = this.host.nativeElement.querySelector('.scroll-reveal') as HTMLElement | null;
      if (!el) return;

      if (this.delay() > 0) {
        el.style.transitionDelay = `${this.delay()}s`;
      }

      this.observer = new IntersectionObserver(
        (entries) => {
          for (const entry of entries) {
            entry.target.classList.toggle('is-visible', entry.isIntersecting);
          }
        },
        { threshold: 0.2, rootMargin: '-10% 0px -10% 0px' },
      );
      this.observer.observe(el);
    });
  }

  ngOnDestroy() {
    this.observer?.disconnect();
  }
}
