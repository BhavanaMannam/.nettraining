import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.spec';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark px-4">
      <a class="navbar-brand fw-bold" routerLink="/">Employee Portal</a>
      <div class="collapse navbar-collapse">
        <ul class="navbar-nav me-auto">
          <!-- Admin Navigation Links -->
          <ng-container *ngIf="authService.getRole() === 'ADMIN'">
            <li class="nav-item">
              <a class="nav-link" routerLink="/admin/dashboard" routerLinkActive="active">Dashboard</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" routerLink="/admin/employees" routerLinkActive="active">Employees</a>
            </li>
          </ng-container>

          <!-- Employee Navigation Links -->
          <ng-container *ngIf="authService.getRole() === 'EMPLOYEE'">
            <li class="nav-item">
              <a class="nav-link" routerLink="/employee/dashboard" routerLinkActive="active">My Dashboard</a>
            </li>
          </ng-container>
        </ul>

        <!-- Login / Logout Toggle -->
        <div class="d-flex align-items-center gap-3">
          <span *ngIf="authService.isLoggedIn()" class="text-light small">
            Role: <strong>{{ authService.getRole() }}</strong>
          </span>
          <a *ngIf="!authService.isLoggedIn()" routerLink="/login" class="btn btn-outline-light btn-sm">
            Login
          </a>
          <button *ngIf="authService.isLoggedIn()" (click)="authService.logout()" class="btn btn-danger btn-sm">
            Logout
          </button>
        </div>
      </div>
    </nav>
  `
})
export class HeaderComponent {
  authService = inject(AuthService);
}