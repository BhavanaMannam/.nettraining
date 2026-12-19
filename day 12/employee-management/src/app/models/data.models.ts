export interface User {
  email: string;
  role: 'ADMIN' | 'EMPLOYEE';
  name: string;
}

export interface Employee {
  id: number;
  name: string;
  email: string;
  department: string;
  designation: string;
  status: string;
}

export interface Task {
  id: number;
  title: string;
  dueDate: string;
  status: 'Pending' | 'In Progress' | 'Completed';
}