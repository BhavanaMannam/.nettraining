import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, FormsModule, ShowCard],
  templateUrl: './shows.html'
})
export class Shows implements OnInit {
  private showService = inject(ShowService);

  shows: Show[] = [];
  isLoading: boolean = false;
  errorMessage: string = '';

  searchQuery: string = '';
  selectedLanguage: string = 'All';
  selectedGenre: string = 'All';
  selectedRating: string = 'All';
  selectedStatus: string = 'All';

  ngOnInit(): void {
    this.loadAllShows();
  }

  loadAllShows(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.showService.getAllShows().subscribe({
      next: (data) => {
        this.shows = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to fetch TV shows from TVmaze API. Please try again later.';
        this.isLoading = false;
      }
    });
  }

  onSearch(): void {
    const query = this.searchQuery.trim();
    if (!query) {
      this.loadAllShows();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.showService.searchShows(query).subscribe({
      next: (data) => {
        this.shows = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Search request failed. Please check your connection and try again.';
        this.isLoading = false;
      }
    });
  }

  get languages(): string[] {
    const langs = this.shows
      .map(s => s.language)
      .filter((lang): lang is string => Boolean(lang));
    return ['All', ...Array.from(new Set(langs)).sort()];
  }

  get genres(): string[] {
    const allGenres = this.shows.flatMap(s => s.genres || []);
    return ['All', ...Array.from(new Set(allGenres)).sort()];
  }

  get filteredShows(): Show[] {
    return this.shows.filter(show => {
      const matchesLanguage =
        this.selectedLanguage === 'All' || show.language === this.selectedLanguage;

      const matchesGenre =
        this.selectedGenre === 'All' || (show.genres && show.genres.includes(this.selectedGenre));

      const avg = show.rating?.average ?? null;
      let matchesRating = true;
      if (this.selectedRating === '9+') {
        matchesRating = avg !== null && avg >= 9;
      } else if (this.selectedRating === '8+') {
        matchesRating = avg !== null && avg >= 8;
      } else if (this.selectedRating === '6+') {
        matchesRating = avg !== null && avg >= 6;
      } else if (this.selectedRating === 'below6') {
        matchesRating = avg !== null && avg < 6;
      }

      const matchesStatus =
        this.selectedStatus === 'All' || show.status === this.selectedStatus;

      return matchesLanguage && matchesGenre && matchesRating && matchesStatus;
    });
  }

  resetFilters(): void {
    this.searchQuery = '';
    this.selectedLanguage = 'All';
    this.selectedGenre = 'All';
    this.selectedRating = 'All';
    this.selectedStatus = 'All';
    this.loadAllShows();
  }
}
