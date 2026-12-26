import { Component } from '@angular/core';
import { Students } from './pages/students/students';
import { StudentList } from './pages/student-list/student-list';
import { EmployeeList } from './pages/employee-list/employee-list';

@Component({
  imports:[Students, StudentList, EmployeeList],
  selector: "app-root",
  templateUrl:"./app.html",
  styleUrl:"./app.css"
})
export class App {
    name="Home"
}
