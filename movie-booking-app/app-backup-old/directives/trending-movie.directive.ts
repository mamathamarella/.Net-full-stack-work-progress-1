import { Directive, ElementRef, Input, OnChanges } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]'
})
export class TrendingMovieDirective implements OnChanges {

  @Input() appTrendingMovie = 0;

  constructor(private element: ElementRef) { }

  ngOnChanges(): void {
    if (this.appTrendingMovie >= 8.5) {
      this.element.nativeElement.style.border = '2px solid gold';
    }
  }
}
