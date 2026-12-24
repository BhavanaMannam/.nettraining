import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApplicationService } from '../../services/application.service';
import { JobApplication } from '../../models/application.model';
import { SkillsSummaryPipe } from '../../pipes/skills-summary.pipe';

@Component({
  selector: 'app-application-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, SkillsSummaryPipe],
  templateUrl: './application-list.html'
})
export class ApplicationList implements OnInit {
  private applicationService = inject(ApplicationService);

  applications: JobApplication[] = [];
  searchControl = new FormControl('');
  roleFilterControl = new FormControl('All');

  jobRoles: string[] = [
    'All',
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  get filteredApplications(): JobApplication[] {
    const searchTerm = (this.searchControl.value || '').trim().toLowerCase();
    const selectedRole = this.roleFilterControl.value || 'All';

    return this.applications.filter(app => {
      const matchesName = app.personalInformation.fullName.toLowerCase().includes(searchTerm);
      const matchesRole =
        selectedRole === 'All' || app.professionalInformation.jobRole === selectedRole;
      return matchesName && matchesRole;
    });
  }

  onDelete(id: string): void {
    this.applicationService.deleteApplication(id);
    this.loadApplications();
  }

  clearFilters(): void {
    this.searchControl.setValue('');
    this.roleFilterControl.setValue('All');
  }
}
