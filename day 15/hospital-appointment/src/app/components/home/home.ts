import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html'
})
export class Home {
  hospitalTitle: string = 'Welcome to Apollo Care Multi-Specialty Hospital';
  hospitalTagline: string = 'Compassionate Healthcare, Advanced Diagnostics & 24/7 Specialist Consultations';
  hospitalDescription: string =
    'Book outpatient appointments seamlessly across General Medicine, Cardiology, Dermatology, Orthopedics, and Neurology with instant confirmation and real-time schedule management.';
  hospitalImageUrl: string =
    'https://images.unsplash.com/photo-1519494026892-80bbd2d6fd0d?auto=format&fit=crop&w=900&q=80';
  fallbackImageUrl: string =
    'https://placehold.co/800x450/0d6efd/ffffff?text=Apollo+Care+Hospital';
}
