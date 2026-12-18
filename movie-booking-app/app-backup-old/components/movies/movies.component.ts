import { Component } from '@angular/core';
import { Movie } from '../../models/movie';

@Component({
  selector: 'app-movies',
  templateUrl: './movies.component.html',
  styleUrls: ['./movies.component.css']
})
export class MoviesComponent {

  searchText = '';
  selectedLanguage = 'All';
  selectedStatus = 'All';
  bookingMessage = '';

  movies: Movie[] = [
    {
      id: 1,
      name: 'Pushpa 2',
      poster: 'https://image.tmdb.org/t/p/w500/1f3qspv64L5FXrRy0MF8X1r2d4D.jpg',
      language: 'Telugu',
      genre: 'Action',
      description: 'A powerful story of a man who rises through the world of red sandalwood smuggling.',
      releaseDate: '2024-12-05',
      duration: '3h 20m',
      ticketPrice: 250,
      discount: 10,
      rating: 8.2,
      availableSeats: 25,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM']
    },
    {
      id: 2,
      name: 'RRR',
      poster: 'https://image.tmdb.org/t/p/w500/u0XUBNQWlOvrh0Gd97ARGhO9K0.jpg',
      language: 'Telugu',
      genre: 'Action / Drama',
      description: 'An epic fictional story about two legendary revolutionaries and their friendship.',
      releaseDate: '2022-03-25',
      duration: '3h 7m',
      ticketPrice: 220,
      discount: 5,
      rating: 8.0,
      availableSeats: 45,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['11:00 AM', '3:00 PM', '7:00 PM']
    },
    {
      id: 3,
      name: 'Kalki 2898 AD',
      poster: 'https://image.tmdb.org/t/p/w500/placeholder.jpg',
      language: 'Telugu',
      genre: 'Sci-Fi',
      description: 'A futuristic epic inspired by ancient mythology and the journey of a mysterious hero.',
      releaseDate: '2024-06-27',
      duration: '3h',
      ticketPrice: 300,
      discount: 10,
      rating: 8.1,
      availableSeats: 0,
      totalSeats: 100,
      status: 'Housefull',
      showTimings: ['10:30 AM', '2:30 PM', '6:30 PM']
    },
    {
      id: 4,
      name: 'Devara',
      poster: 'https://image.tmdb.org/t/p/w500/placeholder.jpg',
      language: 'Telugu',
      genre: 'Action',
      description: 'A coastal action drama about courage, power and the secrets of the sea.',
      releaseDate: '2024-09-27',
      duration: '2h 57m',
      ticketPrice: 240,
      discount: 0,
      rating: 7.5,
      availableSeats: 30,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['9:30 AM', '1:30 PM', '5:30 PM']
    },
    {
      id: 5,
      name: 'Game Changer',
      poster: 'https://image.tmdb.org/t/p/w500/placeholder.jpg',
      language: 'Telugu',
      genre: 'Political Action',
      description: 'An honest officer takes on corruption and fights for justice.',
      releaseDate: '2027-01-10',
      duration: '2h 45m',
      ticketPrice: 280,
      discount: 0,
      rating: 7.2,
      availableSeats: 100,
      totalSeats: 100,
      status: 'Coming Soon',
      showTimings: ['10:00 AM', '2:00 PM', '6:00 PM']
    },
    {
      id: 6,
      name: 'Avatar',
      poster: 'https://image.tmdb.org/t/p/w500/kyeqWdyUXW608qlYkRqosgbbJyK.jpg',
      language: 'English',
      genre: 'Sci-Fi / Adventure',
      description: 'A journey into a breathtaking alien world filled with wonder and adventure.',
      releaseDate: '2027-02-15',
      duration: '3h 12m',
      ticketPrice: 350,
      discount: 15,
      rating: 8.5,
      availableSeats: 80,
      totalSeats: 100,
      status: 'Coming Soon',
      showTimings: ['11:00 AM', '3:00 PM', '7:00 PM']
    },
    {
      id: 7,
      name: 'Jersey',
      poster: 'https://image.tmdb.org/t/p/w500/placeholder.jpg',
      language: 'Telugu',
      genre: 'Sports / Drama',
      description: 'A former cricketer tries to fulfill his dream and prove himself to his son.',
      releaseDate: '2022-04-22',
      duration: '2h 40m',
      ticketPrice: 180,
      discount: 5,
      rating: 8.0,
      availableSeats: 55,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['9:00 AM', '12:30 PM', '4:00 PM']
    },
    {
      id: 8,
      name: 'Sita Ramam',
      poster: 'https://image.tmdb.org/t/p/w500/placeholder.jpg',
      language: 'Telugu',
      genre: 'Romance / Drama',
      description: 'A beautiful love story unfolds through letters, memories and destiny.',
      releaseDate: '2022-08-05',
      duration: '2h 43m',
      ticketPrice: 200,
      discount: 10,
      rating: 8.6,
      availableSeats: 40,
      totalSeats: 100,
      status: 'Now Showing',
      showTimings: ['10:00 AM', '1:30 PM', '5:00 PM']
    }
  ];

  get filteredMovies(): Movie[] {
    return this.movies.filter(movie => {
      const matchesSearch = movie.name.toLowerCase()
        .includes(this.searchText.toLowerCase());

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

    if (movie.availableSeats > 0) {
      movie.availableSeats--;

      this.bookingMessage =
        'Ticket booked successfully for ' + movie.name + '!';

      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }
    } else {
      movie.status = 'Housefull';
      this.bookingMessage = 'Sorry! No seats available.';
    }
  }
}
