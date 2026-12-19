
import { Component, Input } from '@angular/core';
import { Show } from '../../models/show';

@Component({
  selector: 'app-show-card',
  standalone: false,
  templateUrl: './show-card.html',
  styleUrl: './show-card.css'
})
export class ShowCardComponent {
  @Input() show!: Show;
}
