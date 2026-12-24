import { Component, Input } from '@angular/core';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-summary',
  standalone: true,
  templateUrl: './appointment-summary.html'
})
export class AppointmentSummary {
  @Input() appointments: Appointment[] = [];

  get totalAppointments(): number {
    return this.appointments.length;
  }

  get confirmedAppointments(): number {
    return this.appointments.filter(a => a.status === 'Confirmed').length;
  }

  get cancelledAppointments(): number {
    return this.appointments.filter(a => a.status === 'Cancelled').length;
  }
}
