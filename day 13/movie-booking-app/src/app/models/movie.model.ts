export type MovieStatus = 'Now Showing' | 'Coming Soon' | 'Housefull';

export interface Movie {
  id: number;
  name: string;
  poster: string;
  language: string;
  genre: string;
  description: string;
  releaseDate: Date;
  duration: number;
  ticketPrice: number;
  discountPercentage: number;
  rating: number;
  totalSeats: number;
  availableSeats: number;
  status: MovieStatus;
  showTimings: string[];
}
