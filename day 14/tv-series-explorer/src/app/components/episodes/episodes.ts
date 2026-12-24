import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ShowService } from '../../services/show';
import { Episode } from '../../models/show.model';
import { RuntimeFormatPipe } from '../../pipes/runtime-format';
import { ShortDescriptionPipe } from '../../pipes/short-description';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './episodes.html'
})
export class Episodes implements OnInit {
  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);

  showId: number = 0;
  episodes: Episode[] = [];
  selectedSeason: string = 'All';
  isLoading: boolean = false;
  errorMessage: string = '';
  readonly fallbackImage = 'https://placehold.co/400x225/212529/ffffff?text=No+Episode+Image';

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    this.showId = Number(idParam);

    if (!this.showId) {
      this.errorMessage = 'Invalid Show ID.';
      return;
    }

    this.isLoading = true;
    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data) => {
        this.episodes = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to fetch episodes for this show.';
        this.isLoading = false;
      }
    });
  }

  get seasons(): number[] {
    return Array.from(new Set(this.episodes.map(ep => ep.season))).sort((a, b) => a - b);
  }

  get filteredEpisodes(): Episode[] {
    if (this.selectedSeason === 'All') {
      return this.episodes;
    }
    const seasonNum = Number(this.selectedSeason);
    return this.episodes.filter(ep => ep.season === seasonNum);
  }
}
