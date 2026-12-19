
import { Component, Input } from '@angular/core';
import { Show } from '../../models/show';

@Component({
  selector: 'app-show-card',
  templateUrl: './show-card.component.html',
  styleUrls: ['./show-card.component.css']
})
export class ShowCardComponent {
  @Input() show!: Show;
}
