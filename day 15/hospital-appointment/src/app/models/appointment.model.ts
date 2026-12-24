export type AppointmentStatus = 'Confirmed' | 'Cancelled';

export interface Appointment {
  id: string;
  patientName: string;
  email: string;
  phoneNumber: string;
  age: number;
  gender: string;
  department: string;
  doctorName: string;
  appointmentDate: string;
  appointmentTime: string;
  reasonForVisit: string;
  termsAccepted: boolean;
  status: AppointmentStatus;
}

export interface DepartmentDoctors {
  department: string;
  doctors: string[];
}
