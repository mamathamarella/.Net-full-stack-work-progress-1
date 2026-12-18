import { Directive, ElementRef, HostListener } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]'
})
export class MovieHighlightDirective {

  constructor(private element: ElementRef) { }

  @HostListener('mouseenter')
  onMouseEnter(): void {
    this.element.nativeElement.style.borderColor = '#ffb84d';
  }

  @HostListener('mouseleave')
  onMouseLeave(): void {
    this.element.nativeElement.style.borderColor = '#2a334d';
  }
}
