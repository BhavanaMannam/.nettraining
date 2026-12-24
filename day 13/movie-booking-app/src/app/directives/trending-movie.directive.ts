import { Directive, ElementRef, Input, OnChanges, Renderer2 } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]'
})
export class TrendingMovieDirective implements OnChanges {
  @Input('appTrendingMovie') rating: number = 0;

  constructor(private el: ElementRef, private renderer: Renderer2) {}

  ngOnChanges(): void {
    if (this.rating >= 8.5) {
      this.renderer.setStyle(this.el.nativeElement, 'border', '2px solid #ffc107');
      this.renderer.setStyle(this.el.nativeElement, 'box-shadow', '0 0.5rem 1rem rgba(255, 193, 7, 0.25)');
    } else {
      this.renderer.removeStyle(this.el.nativeElement, 'border');
      this.renderer.removeStyle(this.el.nativeElement, 'box-shadow');
    }
  }
}
