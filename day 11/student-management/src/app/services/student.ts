import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Student } from '../data/students.data';

interface RandomUser {
  name: {
    first: string;
    last: string;
  };
  email: string;
  picture: {
    large: string;
  };
}

interface RandomUserResponse {
  results: RandomUser[];
}

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private http = inject(HttpClient);
  // Fixed seed ensures consistent IDs and photos across list and detail views
  // Remove '&nat=in' if you prefer international names instead of Indian names
  private apiUrl = 'https://randomuser.me/api/?results=12&seed=studenthub2026&nat=in';
  private departments: Array<'CSE' | 'ECE' | 'IT'> = ['CSE', 'ECE', 'IT'];

  getStudents(): Observable<Student[]> {
    return this.http.get<RandomUserResponse>(this.apiUrl).pipe(
      map((res) => res.results.map((user, index) => this.mapToStudent(user, index)))
    );
  }

  getStudentById(id: number): Observable<Student | undefined> {
    return this.getStudents().pipe(
      map((students) => students.find((s) => s.id === id))
    );
  }

  private mapToStudent(user: RandomUser, index: number): Student {
    const dept = this.departments[index % this.departments.length];
    const fullName = `${user.name.first} ${user.name.last}`;

    return {
      id: 101 + index, // 101, 102, 103...
      rollNumber: `23481A0${501 + index}`,
      name: fullName,
      department: dept,
      year: `${(index % 3) + 2}nd Year`,
      email: `${user.name.first.toLowerCase()}.${user.name.last.toLowerCase()}@srgec.edu.in`,
      gpa: Number((8.2 + (index % 15) * 0.1).toFixed(2)),
      image: user.picture.large // Real human portrait photograph
    };
  }
}