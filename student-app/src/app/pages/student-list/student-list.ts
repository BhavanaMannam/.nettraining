import { Component } from '@angular/core';
import { students } from '../../model/students-model';
import { StudentType } from '../../types/student-types';
import { CommonModule } from '@angular/common';

@Component({
  imports: [CommonModule],
  selector: 'app-student-list',
  styleUrl: './student-list.css',
  templateUrl: './student-list.html',
})
export class StudentList {
  allStudent:StudentType[]=students;
}
