
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ShowService } from '../../services/show';
import { Episode } from '../../models/episode';

@Component({
  selector: 'app-episodes',
  standalone: false,
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class EpisodesComponent implements OnInit {

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];
  seasons: number[] = [];

  selectedSeason = 0;
  showId = 0;
  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      this.showId = Number(params.get('id'));

      if (!this.showId || this.showId < 1) {
        this.errorMessage = 'Invalid show ID.';
        this.loading = false;
        return;
      }

      this.loadEpisodes();
    });
  }

  loadEpisodes(): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getEpisodesByShowId(this.showId).subscribe({
      next: (data: Episode[]) => {
        this.episodes = data;

        const seasonNumbers: number[] = data.map(
          (episode: Episode) => episode.season
        );

        this.seasons = Array.from(new Set<number>(seasonNumbers))
          .sort((a: number, b: number) => a - b);

        this.filteredEpisodes = [...data];
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load episodes.';
        this.loading = false;
      }
    });
  }

  filterSeason(): void {
    this.filteredEpisodes = this.selectedSeason === 0
      ? [...this.episodes]
      : this.episodes.filter(
          (episode: Episode) => episode.season === this.selectedSeason
        );
  }
}
