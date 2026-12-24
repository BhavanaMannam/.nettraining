import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Episode, SearchResult, Show } from '../models/show.model';

@Injectable({
  providedIn: 'root'
})
export class ShowService {
  private http = inject(HttpClient);
  private readonly baseUrl = 'https://api.tvmaze.com';

  // All Shows: https://api.tvmaze.com/shows?page=0
  getAllShows(): Observable<Show[]> {
    return this.http.get<Show[]>(`${this.baseUrl}/shows?page=0`);
  }

  // Show Details: https://api.tvmaze.com/shows/1
  getShowById(id: number): Observable<Show> {
    return this.http.get<Show>(`${this.baseUrl}/shows/${id}`);
  }

  // Search Shows: https://api.tvmaze.com/search/shows?q=batman
  searchShows(name: string): Observable<Show[]> {
    return this.http
      .get<SearchResult[]>(`${this.baseUrl}/search/shows?q=${encodeURIComponent(name)}`)
      .pipe(map(results => results.map(item => item.show)));
  }

  // Show Episodes: https://api.tvmaze.com/shows/1/episodes
  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http.get<Episode[]>(`${this.baseUrl}/shows/${id}/episodes`);
  }
}