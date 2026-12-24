import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { Movie } from '../../models/movie.model';

@Component({
  selector: 'app-movie-card',
  templateUrl: './movie-card.component.html',
  styleUrls: ['./movie-card.component.css']
})
export class MovieCardComponent implements OnInit {
  @Input() movie!: Movie;
  @Output() bookTicket = new EventEmitter<Movie>();
  @Output() inspectMovie = new EventEmitter<Movie>();

  selectedTiming: string = '';

  ngOnInit(): void {
    if (this.movie?.showTimings?.length) {
      this.selectedTiming = this.movie.showTimings[0];
    }
  }

  getRatingColor(rating: number): string {
    if (rating >= 8) return 'green';
    if (rating >= 5) return 'orange';
    return 'red';
  }

  getSeatAvailabilityPercent(): number {
    return Math.round((this.movie.availableSeats / this.movie.totalSeats) * 100);
  }

  onBook(): void {
    this.bookTicket.emit(this.movie);
  }

  onInspect(): void {
    this.inspectMovie.emit(this.movie);
  }
}
