import { Component } from '@angular/core';
import { Movie } from '../../models/movie';

@Component({
  selector: 'app-movies',
  standalone: false,
  templateUrl: './movies.component.html',
  styleUrls: ['./movies.component.css']
})
export class MoviesComponent {

  searchText: string = '';
  selectedLanguage: string = 'All';
  selectedStatus: string = 'All';
  bookingMessage: string = '';

  languages: string[] = ['All', 'Telugu', 'Hindi', 'English', 'Tamil'];
  statuses: string[] = ['All', 'Now Showing', 'Coming Soon', 'Housefull'];

  movies: Movie[] = [
    {
      id: 1,
      name: 'Pushpa 2: The Rule',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=PUSHPA+2',
      language: 'Telugu',
      genre: 'Action / Drama',
      description: 'Pushpa returns with a powerful story of ambition, action and rivalry.',
      releaseDate: '05-12-2024',
      duration: '3h 20m',
      ticketPrice: 250,
      discount: 10,
      rating: 8.2,
      availableSeats: 80,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM', '9:30 PM'],
      trending: true
    },
    {
      id: 2,
      name: 'RRR',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=RRR',
      language: 'Telugu',
      genre: 'Action / Drama',
      description: 'An epic action drama about friendship, courage and freedom.',
      releaseDate: '25-03-2022',
      duration: '3h 7m',
      ticketPrice: 220,
      discount: 5,
      rating: 8.0,
      availableSeats: 65,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['11:00 AM', '3:00 PM', '7:00 PM'],
      trending: true
    },
    {
      id: 3,
      name: 'Kalki 2898 AD',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=KALKI+2898+AD',
      language: 'Telugu',
      genre: 'Sci-Fi / Action',
      description: 'A futuristic epic inspired by mythology and destiny.',
      releaseDate: '27-06-2024',
      duration: '3h 1m',
      ticketPrice: 300,
      discount: 10,
      rating: 8.1,
      availableSeats: 0,
      totalSeats: 100,
      status: 'Housefull',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM'],
      trending: true
    },
    {
      id: 4,
      name: 'Devara',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=DEVARA',
      language: 'Telugu',
      genre: 'Action / Drama',
      description: 'A coastal action drama filled with courage and revenge.',
      releaseDate: '27-09-2024',
      duration: '2h 57m',
      ticketPrice: 240,
      discount: 0,
      rating: 7.5,
      availableSeats: 45,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:30 AM', '2:30 PM', '6:30 PM'],
      trending: false
    },
    {
      id: 5,
      name: 'Game Changer',
      poster: 'https://placehold.co/300x450/171717/FF4444?text=GAME+CHANGER',
      language: 'Telugu',
      genre: 'Political / Action',
      description: 'A political action drama about fighting corruption.',
      releaseDate: '10-01-2025',
      duration: '2h 45m',
      ticketPrice: 200,
      discount: 0,
      rating: 5.8,
      availableSeats: 75,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['11:00 AM', '3:00 PM', '7:00 PM'],
      trending: false
    },
    {
      id: 6,
      name: 'Avatar',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=AVATAR',
      language: 'English',
      genre: 'Sci-Fi / Adventure',
      description: 'An adventure through a breathtaking alien world.',
      releaseDate: '18-12-2009',
      duration: '2h 42m',
      ticketPrice: 350,
      discount: 15,
      rating: 8.5,
      availableSeats: 90,
      totalSeats: 100,
      status: 'Coming Soon',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM'],
      trending: true
    },
    {
      id: 7,
      name: 'Jersey',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=JERSEY',
      language: 'Telugu',
      genre: 'Sports / Drama',
      description: 'An emotional story of a cricketer chasing his dream.',
      releaseDate: '19-04-2019',
      duration: '2h 37m',
      ticketPrice: 180,
      discount: 5,
      rating: 8.0,
      availableSeats: 50,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:00 AM', '1:30 PM', '5:00 PM'],
      trending: true
    },
    {
      id: 8,
      name: 'Sita Ramam',
      poster: 'https://placehold.co/300x450/171717/FFD700?text=SITA+RAMAM',
      language: 'Telugu',
      genre: 'Romance / Drama',
      description: 'A beautiful romantic story told through letters.',
      releaseDate: '05-08-2022',
      duration: '2h 43m',
      ticketPrice: 200,
      discount: 10,
      rating: 8.6,
      availableSeats: 60,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:30 AM', '2:30 PM', '6:30 PM'],
      trending: true
    }
  ];

  get filteredMovies(): Movie[] {
    return this.movies.filter(movie => {
      const matchesSearch =
        movie.name.toLowerCase().includes(this.searchText.toLowerCase());

      const matchesLanguage =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const matchesStatus =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return matchesSearch && matchesLanguage && matchesStatus;
    });
  }

  bookTicket(movie: Movie): void {
    if (movie.status === 'Coming Soon') {
      this.bookingMessage = movie.name + ' advance booking will open soon!';
      return;
    }

    if (movie.availableSeats <= 0) {
      movie.status = 'Housefull';
      this.bookingMessage = movie.name + ' is Housefull!';
      return;
    }

    movie.availableSeats--;

    if (movie.availableSeats === 0) {
      movie.status = 'Housefull';
    }

    this.bookingMessage = 'Ticket booked successfully for ' + movie.name;
  }

  getFinalPrice(movie: Movie): number {
    return movie.ticketPrice -
      (movie.ticketPrice * movie.discount / 100);
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedLanguage = 'All';
    this.selectedStatus = 'All';
  }
}