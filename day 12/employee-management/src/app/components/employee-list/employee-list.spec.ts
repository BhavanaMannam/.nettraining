import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Employee } from '../../models/data.models';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card shadow-sm">
      <div class="card-header d-flex justify-content-between align-items-center bg-white">
        <h5 class="mb-0">Employee Directory</h5>
        <button class="btn btn-success btn-sm" (click)="onAction('Add')">+ Add Employee</button>
      </div>
      <div class="table-responsive">
        <table class="table table-hover align-middle mb-0">
          <thead class="table-light">
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Email</th>
              <th>Department</th>
              <th>Designation</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let emp of employees">
              <td>{{ emp.id }}</td>
              <td class="fw-semibold">{{ emp.name }}</td>
              <td>{{ emp.email }}</td>
              <td>{{ emp.department }}</td>
              <td>{{ emp.designation }}</td>
              <td>
                <button class="btn btn-warning btn-sm me-2" (click)="onAction('Edit', emp)">Edit</button>
                <button class="btn btn-danger btn-sm" (click)="onDelete(emp.id)">Delete</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `
})
export class EmployeeListComponent {
  @Input() employees: Employee[] = [
    { id: 101, name: 'Ananya Sharma', email: 'ananya@company.com', department: 'Engineering', designation: 'Frontend Developer', status: 'Active' },
    { id: 102, name: 'Karthik Rao', email: 'employee@gmail.com', department: 'Data Science', designation: 'AI Engineer', status: 'Active' },
    { id: 103, name: 'Priya Nair', email: 'priya@company.com', department: 'Human Resources', designation: 'HR Manager', status: 'Active' },
    { id: 104, name: 'Rahul Verma', email: 'rahul@company.com', department: 'Cloud Ops', designation: 'DevOps Engineer', status: 'Active' },
    { id: 105, name: 'Sneha Reddy', email: 'sneha@company.com', department: 'Product', designation: 'Product Analyst', status: 'Active' }
  ];

  onAction(action: string, emp?: Employee): void {
    alert(`${action} action triggered${emp ? ' for ' + emp.name : ''}.`);
  }

  onDelete(id: number): void {
    this.employees = this.employees.filter(e => e.id !== id);
  }
}