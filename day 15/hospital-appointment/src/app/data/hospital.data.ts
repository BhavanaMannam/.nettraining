import { Appointment, DepartmentDoctors } from '../models/appointment.model';

export const DEPARTMENTS_DATA: DepartmentDoctors[] = [
  {
    department: 'General Medicine',
    doctors: ['Dr. Ramesh Kumar', 'Dr. Ananya Sharma', 'Dr. Suresh Reddy']
  },
  {
    department: 'Cardiology',
    doctors: ['Dr. Vikramaditya Rao', 'Dr. Meera Nair', 'Dr. Karthik Menon']
  },
  {
    department: 'Dermatology',
    doctors: ['Dr. Priya Darshini', 'Dr. Sneha Kulkarni']
  },
  {
    department: 'Orthopedics',
    doctors: ['Dr. Arvind Swamy', 'Dr. Praveen Varma']
  },
  {
    department: 'Neurology',
    doctors: ['Dr. Siddharth Malhotra', 'Dr. Kavitha Iyer']
  }
];

export const INITIAL_APPOINTMENTS: Appointment[] = [
  {
    id: 'APT-1001',
    patientName: 'Rajeshwari Devi',
    email: 'rajeshwari@example.com',
    phoneNumber: '9876543210',
    age: 42,
    gender: 'Female',
    department: 'Cardiology',
    doctorName: 'Dr. Vikramaditya Rao',
    appointmentDate: '2026-12-26',
    appointmentTime: '10:30',
    reasonForVisit: 'Routine heart checkup and blood pressure monitoring.',
    termsAccepted: true,
    status: 'Confirmed'
  },
  {
    id: 'APT-1002',
    patientName: 'Kiran Kumar',
    email: 'kiran.k@example.com',
    phoneNumber: '9123456789',
    age: 29,
    gender: 'Male',
    department: 'Orthopedics',
    doctorName: 'Dr. Arvind Swamy',
    appointmentDate: '2026-12-27',
    appointmentTime: '14:00',
    reasonForVisit: 'Lower back pain evaluation after sports injury.',
    termsAccepted: true,
    status: 'Confirmed'
  },
  {
    id: 'APT-1003',
    patientName: 'Snehalatha Rao',
    email: 'sneha.rao@example.com',
    phoneNumber: '9988776655',
    age: 35,
    gender: 'Female',
    department: 'Dermatology',
    doctorName: 'Dr. Priya Darshini',
    appointmentDate: '2026-12-25',
    appointmentTime: '11:15',
    reasonForVisit: 'Skin allergy consultation and prescription review.',
    termsAccepted: true,
    status: 'Cancelled'
  }
];
