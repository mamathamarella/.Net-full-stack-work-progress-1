import { Component, Input, Output, EventEmitter } from '@angular/core';
import { Movie } from '../../models/movie';

@Component({
  selector: 'app-movie-card',
  standalone: false,
  templateUrl: './movie-card.component.html',
  styleUrls: ['./movie-card.component.css']
})
export class MovieCardComponent {

  @Input() movie!: Movie;

  @Output() book = new EventEmitter<Movie>();

  get finalPrice(): number {
    return this.movie.ticketPrice -
      (this.movie.ticketPrice * this.movie.discount / 100);
  }

  get isFlop(): boolean {
    return this.movie.rating <= 6;
  }

  get isTrending(): boolean {
    return this.movie.trending === true;
  }

  bookTicket(): void {
    this.book.emit(this.movie);
  }
}