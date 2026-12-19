import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.spec';
import { EmployeeListComponent } from '../employee-list/employee-list.spec';
import { Employee } from '../../models/data.models';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, EmployeeListComponent],
  template: `
    <div class="container my-4">
      <div class="p-4 bg-primary text-white rounded shadow-sm mb-4">
        <h2>Welcome, {{ user?.name }}!</h2>
        <p class="mb-0">Admin Control Panel — Manage organization staff and records.</p>
      </div>

      <div class="row mb-4">
        <div class="col-md-4">
          <div class="card border-primary shadow-sm">
            <div class="card-body">
              <h6 class="text-muted text-uppercase">Total Employees</h6>
              <h2 class="fw-bold text-primary mb-0">{{ employeeData.length }}</h2>
            </div>
          </div>
        </div>
      </div>

      <app-employee-list [employees]="employeeData"></app-employee-list>
    </div>
  `
})
export class AdminDashboardComponent {
  private authService = inject(AuthService);
  user = this.authService.getCurrentUser();

  employeeData: Employee[] = [
    { id: 101, name: 'Ananya Sharma', email: 'ananya@company.com', department: 'Engineering', designation: 'Frontend Developer', status: 'Active' },
    { id: 102, name: 'Karthik Rao', email: 'employee@gmail.com', department: 'Data Science', designation: 'AI Engineer', status: 'Active' },
    { id: 103, name: 'Priya Nair', email: 'priya@company.com', department: 'Human Resources', designation: 'HR Manager', status: 'Active' },
    { id: 104, name: 'Rahul Verma', email: 'rahul@company.com', department: 'Cloud Ops', designation: 'DevOps Engineer', status: 'Active' },
    { id: 105, name: 'Sneha Reddy', email: 'sneha@company.com', department: 'Product', designation: 'Product Analyst', status: 'Active' }
  ];
}