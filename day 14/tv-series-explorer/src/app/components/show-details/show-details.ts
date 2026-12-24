import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';
import { RatingStatusPipe } from '../../pipes/rating-status';
import { RuntimeFormatPipe } from '../../pipes/runtime-format';
import { GenreFormatPipe } from '../../pipes/genre-format';
import { ShortDescriptionPipe } from '../../pipes/short-description';
import { ShowStatusPipe } from '../../pipes/show-status';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RatingStatusPipe,
    RuntimeFormatPipe,
    GenreFormatPipe,
    ShortDescriptionPipe,
    ShowStatusPipe
  ],
  templateUrl: './show-details.html'
})
export class ShowDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  show: Show | null = null;
  isLoading: boolean = false;
  errorMessage: string = '';
  readonly fallbackImage = 'https://placehold.co/400x560/212529/ffffff?text=No+Poster';

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    const showId = Number(idParam);

    if (!showId) {
      this.errorMessage = 'Invalid Show ID.';
      return;
    }

    this.isLoading = true;
    this.showService.getShowById(showId).subscribe({
      next: (data) => {
        this.show = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load show details. Please try again later.';
        this.isLoading = false;
      }
    });
  }
}
