import { Component } from '@angular/core';
import { StudentType } from './../../types/student-types';
import { students } from '../../model/students-model';
import { CommonModule } from '@angular/common';
@Component({
  imports: [CommonModule],
  selector: 'app-students',
  styleUrl: './students.css',
  templateUrl: './students.html',
})
export class Students {
  allStudent: StudentType[] = students;
}
