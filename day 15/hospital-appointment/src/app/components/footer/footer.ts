import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  templateUrl: './footer.html'
})
export class Footer {
  contactEmail: string = 'support@apollocarehospital.example.com';
  contactPhone: string = '+91 98765 43210';
  hospitalAddress: string = '120 Health Avenue, Vijayawada, Andhra Pradesh';
}
