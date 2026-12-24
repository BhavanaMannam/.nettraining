import { Component, EventEmitter, Output } from '@angular/core';
import { MOVIES_DATA } from '../../data/movies.data';
import { Movie } from '../../models/movie.model';

@Component({
  selector: 'app-movies',
  templateUrl: './movies.component.html'
})
export class MoviesComponent {
  @Output() ticketBooked = new EventEmitter<void>();

  movies: Movie[] = MOVIES_DATA;
  selectedLanguage: string = 'All';
  selectedStatus: string = 'All';
  bookingAlertMessage: string = '';
  selectedMovieForDebug: Movie | null = null;

  statuses: string[] = ['All', 'Now Showing', 'Coming Soon', 'Housefull'];

  get languages(): string[] {
    const uniqueLangs = Array.from(new Set(this.movies.map(m => m.language)));
    return ['All', ...uniqueLangs];
  }

  get filteredMovies(): Movie[] {
    return this.movies.filter(movie => {
      const matchesLanguage =
        this.selectedLanguage === 'All' || movie.language === this.selectedLanguage;
      const matchesStatus =
        this.selectedStatus === 'All' || movie.status === this.selectedStatus;
      return matchesLanguage && matchesStatus;
    });
  }

  handleBookTicket(movie: Movie): void {
    if (movie.status === 'Now Showing' && movie.availableSeats > 0) {
      movie.availableSeats--;
      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }
      this.bookingAlertMessage = `Ticket booked for "${movie.name.toUpperCase()}"! Remaining seats: ${movie.availableSeats}.`;
      this.ticketBooked.emit();
    }
  }

  handleInspectMovie(movie: Movie): void {
    this.selectedMovieForDebug = movie;
  }

  resetFilters(): void {
    this.selectedLanguage = 'All';
    this.selectedStatus = 'All';
  }
}
