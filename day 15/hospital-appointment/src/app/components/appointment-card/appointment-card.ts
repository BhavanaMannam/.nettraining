import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './appointment-card.html'
})
export class AppointmentCard {
  @Input({ required: true }) appointment!: Appointment;
  @Output() cancelAppointment = new EventEmitter<string>();

  onCancel(): void {
    this.cancelAppointment.emit(this.appointment.id);
  }
}
