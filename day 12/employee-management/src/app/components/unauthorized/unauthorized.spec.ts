import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth.spec';

@Component({
  selector: 'app-unauthorized',
  standalone: true,
  imports: [RouterModule],
  template: `
    <div class="container text-center my-5">
      <div class="alert alert-danger shadow-sm p-5">
        <h1 class="display-5 fw-bold">403 - Unauthorized Access</h1>
        <p class="lead">You do not have permission to view this page.</p>
        <button class="btn btn-primary mt-3" (click)="goBack()">Go to My Dashboard</button>
      </div>
    </div>
  `
})
export class UnauthorizedComponent {
  private authService = inject(AuthService);

  goBack(): void {
    const role = this.authService.getRole();
    if (role === 'ADMIN') {
      this.authService['router'].navigate(['/admin/dashboard']);
    } else if (role === 'EMPLOYEE') {
      this.authService['router'].navigate(['/employee/dashboard']);
    } else {
      this.authService['router'].navigate(['/login']);
    }
  }
}