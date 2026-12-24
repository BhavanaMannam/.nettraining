import { Component, ElementRef, EventEmitter, Output, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';
import { Appointment, DepartmentDoctors } from '../../models/appointment.model';
import { DEPARTMENTS_DATA } from '../../data/hospital.data';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './appointment-form.html'
})
export class AppointmentForm {
  @Output() appointmentCreated = new EventEmitter<Appointment>();
  @ViewChild('appointmentForm') appointmentFormRef!: NgForm;
  @ViewChild('patientNameInput') patientNameInputRef!: ElementRef<HTMLInputElement>;

  departmentsData: DepartmentDoctors[] = DEPARTMENTS_DATA;
  availableDoctors: string[] = [];
  minDate: string = new Date().toISOString().split('T')[0];

  formData = {
    patientName: '',
    email: '',
    phoneNumber: '',
    age: null as number | null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reasonForVisit: '',
    termsAccepted: false
  };

  onDepartmentChange(selectedDept: string): void {
    const found = this.departmentsData.find(d => d.department === selectedDept);
    this.availableDoctors = found ? found.doctors : [];
    this.formData.doctorName = '';
  }

  isPastDate(dateStr: string): boolean {
    if (!dateStr) return false;
    return dateStr < this.minDate;
  }

  onSubmit(form: NgForm): void {
    if (form.invalid || this.isPastDate(this.formData.appointmentDate)) {
      form.control.markAllAsTouched();
      return;
    }

    const newAppointment: Appointment = {
      id: 'APT-' + Math.floor(1000 + Math.random() * 9000),
      patientName: this.formData.patientName.trim(),
      email: this.formData.email.trim(),
      phoneNumber: this.formData.phoneNumber.trim(),
      age: Number(this.formData.age),
      gender: this.formData.gender,
      department: this.formData.department,
      doctorName: this.formData.doctorName,
      appointmentDate: this.formData.appointmentDate,
      appointmentTime: this.formData.appointmentTime,
      reasonForVisit: this.formData.reasonForVisit.trim(),
      termsAccepted: this.formData.termsAccepted,
      status: 'Confirmed'
    };

    this.appointmentCreated.emit(newAppointment);
    this.resetAppointmentForm();
  }

  public resetAppointmentForm(): void {
    this.availableDoctors = [];
    if (this.appointmentFormRef) {
      this.appointmentFormRef.resetForm({
        patientName: '',
        email: '',
        phoneNumber: '',
        age: null,
        gender: '',
        department: '',
        doctorName: '',
        appointmentDate: '',
        appointmentTime: '',
        reasonForVisit: '',
        termsAccepted: false
      });
    }
  }

  public focusPatientName(): void {
    if (this.patientNameInputRef) {
      this.patientNameInputRef.nativeElement.focus();
    }
  }
}
