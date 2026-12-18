export interface Student {
  id: number;
  rollNumber: string;
  name: string;
  department: 'CSE' | 'ECE' | 'IT';
  year: string;
  email: string;
  gpa: number;
  image: string;
}

export const STUDENTS_DATA: Student[] = [
  {
    id: 101,
    rollNumber: '23481A0501',
    name: 'Aarav Sharma',
    department: 'CSE',
    year: '3rd Year',
    email: 'aarav.sharma@srgec.edu.in',
    gpa: 9.1,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Aarav'
  },
  {
    id: 102,
    rollNumber: '23481A0412',
    name: 'Priya Nair',
    department: 'ECE',
    year: '3rd Year',
    email: 'priya.nair@srgec.edu.in',
    gpa: 8.85,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Priya'
  },
  {
    id: 103,
    rollNumber: '23481A1205',
    name: 'Rohan Verma',
    department: 'IT',
    year: '2nd Year',
    email: 'rohan.verma@srgec.edu.in',
    gpa: 8.6,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Rohan'
  },
  {
    id: 104,
    rollNumber: '23481A0518',
    name: 'Ananya Reddy',
    department: 'CSE',
    year: '4th Year',
    email: 'ananya.reddy@srgec.edu.in',
    gpa: 9.4,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Ananya'
  },
  {
    id: 105,
    rollNumber: '23481A0429',
    name: 'Karthik Menon',
    department: 'ECE',
    year: '2nd Year',
    email: 'karthik.menon@srgec.edu.in',
    gpa: 8.3,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Karthik'
  },
  {
    id: 106,
    rollNumber: '23481A1214',
    name: 'Sneha Kulkarni',
    department: 'IT',
    year: '3rd Year',
    email: 'sneha.kulkarni@srgec.edu.in',
    gpa: 9.0,
    image: 'https://api.dicebear.com/7.x/avataaars/svg?seed=Sneha'
  }
];