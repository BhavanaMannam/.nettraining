import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Student } from '../../data/students.data';
import { StudentService } from '../../services/student';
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
  private studentService = inject(StudentService);

  allStudents = signal<Student[]>([]);
  selectedDepartment = signal<string | null>(null);
  isLoading = signal<boolean>(true);
  errorMessage = signal<string>('');

  filteredStudents = computed(() => {
    const dept = this.selectedDepartment();
    const list = this.allStudents();
    return dept ? list.filter((s) => s.department === dept) : list;
  });

  ngOnInit(): void {
    this.studentService.getStudents().subscribe({
      next: (data) => {
        this.allStudents.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load students from DummyJSON.');
        this.isLoading.set(false);
      }
    });

    this.route.queryParamMap.subscribe((params) => {
      const dept = params.get('department');
      this.selectedDepartment.set(dept ? dept.toUpperCase() : null);
    });
  }
}