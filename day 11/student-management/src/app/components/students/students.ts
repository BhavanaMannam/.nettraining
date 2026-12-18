import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { STUDENTS_DATA, Student } from '../../data/students.data';
import { StudentCard } from '../student-card/student-card';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {
  private route = inject(ActivatedRoute);

  allStudents: Student[] = STUDENTS_DATA;
  filteredStudents: Student[] = STUDENTS_DATA;
  selectedDepartment: string | null = null;

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const dept = params.get('department');
      this.selectedDepartment = dept ? dept.toUpperCase() : null;

      if (this.selectedDepartment) {
        this.filteredStudents = this.allStudents.filter(
          (s) => s.department === this.selectedDepartment
        );
      } else {
        this.filteredStudents = this.allStudents;
      }
    });
  }
}