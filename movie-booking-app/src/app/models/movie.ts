export interface Movie {
  id: number;
  name: string;
  poster: string;
  language: string;
  genre: string;
  description: string;
  releaseDate: string;
  duration: string;
  ticketPrice: number;
  discount: number;
  rating: number;
  availableSeats: number;
  totalSeats: number;
  status: 'Now Showing' | 'Coming Soon' | 'Housefull';
  showTimings: string[];
  trending?: boolean;
}