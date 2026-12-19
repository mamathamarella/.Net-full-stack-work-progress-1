
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ShowService } from '../../services/show';
import { Show } from '../../models/show';

@Component({
  selector: 'app-show-details',
  standalone: false,
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetailsComponent implements OnInit {

  show: Show | null = null;
  loading = true;
  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const id = Number(params.get('id'));

      if (!id || id < 1) {
        this.errorMessage = 'Invalid show ID.';
        this.loading = false;
        return;
      }

      this.loadShow(id);
    });
  }

  loadShow(id: number): void {
    this.loading = true;
    this.errorMessage = '';

    this.showService.getShowById(id).subscribe({
      next: (data: Show) => {
        this.show = data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load show details.';
        this.loading = false;
      }
    });
  }
}
