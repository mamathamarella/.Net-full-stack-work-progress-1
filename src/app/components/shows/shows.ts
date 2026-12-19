
import { Component, OnInit } from '@angular/core';
import { Show } from '../../models/show';
import { ShowService } from '../../services/show';

@Component({
  selector: 'app-shows',
  standalone: false,
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';
  selectedLanguage = '';
  selectedGenre = '';
  selectedStatus = '';
  minRating = 0;

  languages: string[] = [];
  genres: string[] = [];
  statuses: string[] = [];

  loading = true;
  errorMessage = '';

  constructor(private showService: ShowService) {}

  ngOnInit(): void {
    this.loadShows();
  }

  loadShows(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({
      next: (data: Show[]) => {
        this.shows = data;

        this.languages = [
          ...new Set(data.map(show => show.language).filter((value): value is string => !!value))
        ].sort();

        this.genres = [
          ...new Set(data.flatMap(show => show.genres))
        ].sort();

        this.statuses = [
          ...new Set(data.map(show => show.status).filter((value): value is string => !!value))
        ].sort();

        this.applyFilters();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load TV shows. Please try again.';
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredShows = this.shows.filter(show => {
      const matchesSearch = show.name.toLowerCase().includes(search);

      const matchesLanguage =
        !this.selectedLanguage || show.language === this.selectedLanguage;

      const matchesGenre =
        !this.selectedGenre || show.genres.includes(this.selectedGenre);

      const matchesStatus =
        !this.selectedStatus || show.status === this.selectedStatus;

      const rating = show.rating?.average ?? 0;
      const matchesRating = rating >= this.minRating;

      return matchesSearch &&
        matchesLanguage &&
        matchesGenre &&
        matchesStatus &&
        matchesRating;
    });
  }

  resetFilters(): void {
    this.searchText = '';
    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedStatus = '';
    this.minRating = 0;
    this.applyFilters();
  }
}
