import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Appointment } from '../../models/appointment.model';
import { DEPARTMENTS_DATA } from '../../data/hospital.data';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html'
})
export class AppointmentList {
  @Input() appointments: Appointment[] = [];
  @Output() cancelAppointment = new EventEmitter<string>();

  searchPatient: string = '';
  selectedDepartment: string = 'All';
  departments: string[] = ['All', ...DEPARTMENTS_DATA.map(d => d.department)];

  get filteredAppointments(): Appointment[] {
    return this.appointments.filter(app => {
      const matchesName = app.patientName
        .toLowerCase()
        .includes(this.searchPatient.trim().toLowerCase());
      const matchesDept =
        this.selectedDepartment === 'All' || app.department === this.selectedDepartment;
      return matchesName && matchesDept;
    });
  }

  onCardCancel(appointmentId: string): void {
    this.cancelAppointment.emit(appointmentId);
  }
}
