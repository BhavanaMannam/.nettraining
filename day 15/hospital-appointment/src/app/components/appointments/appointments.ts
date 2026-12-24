import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment.model';
import { INITIAL_APPOINTMENTS } from '../../data/hospital.data';
import { AppointmentSummary } from '../appointment-summary/appointment-summary';
import { AppointmentForm } from '../appointment-form/appointment-form';
import { AppointmentList } from '../appointment-list/appointment-list';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [CommonModule, AppointmentSummary, AppointmentForm, AppointmentList],
  templateUrl: './appointments.html'
})
export class Appointments {
  @ViewChild(AppointmentForm) appointmentFormComp!: AppointmentForm;

  appointments: Appointment[] = [...INITIAL_APPOINTMENTS];
  notificationMessage: string = '';
  notificationType: 'success' | 'danger' = 'success';

  handleAppointmentBooked(newAppointment: Appointment): void {
    this.appointments = [newAppointment, ...this.appointments];
    this.notificationType = 'success';
    this.notificationMessage = `Appointment ${newAppointment.id} confirmed for ${newAppointment.patientName} with ${newAppointment.doctorName}.`;
  }

  handleCancelAppointment(appointmentId: string): void {
    this.appointments = this.appointments.map(app =>
      app.id === appointmentId ? { ...app, status: 'Cancelled' } : app
    );
    this.notificationType = 'danger';
    this.notificationMessage = `Appointment ${appointmentId} has been cancelled.`;
  }

  clearFormFromParent(): void {
    if (this.appointmentFormComp) {
      this.appointmentFormComp.resetAppointmentForm();
    }
  }

  focusNameFromParent(): void {
    if (this.appointmentFormComp) {
      this.appointmentFormComp.focusPatientName();
    }
  }
}
