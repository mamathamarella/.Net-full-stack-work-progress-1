
import { Directive, ElementRef, HostListener } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: false
})
export class MovieHighlightDirective {

  constructor(private element: ElementRef<HTMLElement>) {}

  @HostListener('mouseenter')
  onMouseEnter(): void {
    this.element.nativeElement.style.borderColor = '#f5b544';
  }

  @HostListener('mouseleave')
  onMouseLeave(): void {
    this.element.nativeElement.style.borderColor = '#28364e';
  }
}
