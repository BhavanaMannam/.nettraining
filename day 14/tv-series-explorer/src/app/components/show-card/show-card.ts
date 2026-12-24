import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Show } from '../../models/show.model';
import { RatingStatusPipe } from '../../pipes/rating-status';
import { RuntimeFormatPipe } from '../../pipes/runtime-format';
import { GenreFormatPipe } from '../../pipes/genre-format';
import { ShowStatusPipe } from '../../pipes/show-status';

@Component({
  selector: 'app-show-card',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShowStatusPipe
  ],
  templateUrl: './show-card.html'
})
export class ShowCard {
  @Input({ required: true }) show!: Show;
  readonly fallbackImage = 'https://placehold.co/300x420/212529/ffffff?text=No+Poster';
}
