import { Component, Input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Student } from '../../data/students.data';

@Component({
  selector: 'app-student-card',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './student-card.html',
  styleUrl: './student-card.css'
})
export class StudentCard {
  @Input({ required: true }) student!: Student;
}