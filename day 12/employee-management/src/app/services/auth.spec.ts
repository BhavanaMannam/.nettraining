import { Injectable, PLATFORM_ID, inject } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Router } from '@angular/router';
import { User } from '../models/data.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly STORAGE_KEY = 'emp_mgmt_user';
  private platformId = inject(PLATFORM_ID);
  private router = inject(Router);

  private isBrowser(): boolean {
    return isPlatformBrowser(this.platformId);
  }

  login(email: string, password: string): boolean {
    let authenticatedUser: User | null = null;

    if (email === 'admin@gmail.com' && password === 'Admin@123') {
      authenticatedUser = { email, role: 'ADMIN', name: 'System Administrator' };
    } else if (email === 'employee@gmail.com' && password === 'Employee@123') {
      authenticatedUser = { email, role: 'EMPLOYEE', name: 'Karthik Rao' };
    }

    if (authenticatedUser && this.isBrowser()) {
      localStorage.setItem(this.STORAGE_KEY, JSON.stringify(authenticatedUser));
      return true;
    }
    return false;
  }

  getCurrentUser(): User | null {
    if (!this.isBrowser()) return null;
    const data = localStorage.getItem(this.STORAGE_KEY);
    return data ? (JSON.parse(data) as User) : null;
  }

  isLoggedIn(): boolean {
    return this.getCurrentUser() !== null;
  }

  getRole(): 'ADMIN' | 'EMPLOYEE' | null {
    return this.getCurrentUser()?.role ?? null;
  }

  logout(): void {
    if (this.isBrowser()) {
      localStorage.removeItem(this.STORAGE_KEY);
    }
    this.router.navigate(['/login']);
  }
}