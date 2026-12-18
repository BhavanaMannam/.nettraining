import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Student } from '../../data/students.data';
import { StudentService } from '../../services/student';

@Component({
  selector: 'app-student-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class StudentDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private studentService = inject(StudentService);

  student = signal<Student | undefined>(undefined);
  isLoading = signal<boolean>(true);

  ngOnInit(): void {
    this.route.paramMap.subscribe((params) => {
      const id = Number(params.get('id'));
      this.isLoading.set(true);

      this.studentService.getStudentById(id).subscribe({
        next: (data) => {
          this.student.set(data);
          this.isLoading.set(false);
        },
        error: () => {
          this.student.set(undefined);
          this.isLoading.set(false);
        }
      });
    });
  }
}