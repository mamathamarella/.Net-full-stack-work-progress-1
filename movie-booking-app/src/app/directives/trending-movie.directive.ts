
import { Directive, ElementRef, Input, OnChanges } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: false
})
export class TrendingMovieDirective implements OnChanges {

  @Input() appTrendingMovie = 0;

  constructor(private element: ElementRef<HTMLElement>) {}

  ngOnChanges(): void {
    if (this.appTrendingMovie >= 8.5) {
      this.element.nativeElement.style.boxShadow =
        '0 0 0 1px rgba(245,181,68,0.5)';
    } else {
      this.element.nativeElement.style.boxShadow = 'none';
    }
  }
}
