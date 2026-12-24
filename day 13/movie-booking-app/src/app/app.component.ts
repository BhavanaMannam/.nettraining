import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html'
})
export class AppComponent {
  totalBookedTickets: number = 0;

  incrementBookedCount(): void {
    this.totalBookedTickets++;
  }
}
