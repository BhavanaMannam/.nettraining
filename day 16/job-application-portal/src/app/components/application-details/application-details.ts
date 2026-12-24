import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApplicationService } from '../../services/application.service';
import { JobApplication } from '../../models/application.model';
import { SkillsSummaryPipe } from '../../pipes/skills-summary.pipe';

@Component({
  selector: 'app-application-details',
  standalone: true,
  imports: [CommonModule, RouterLink, SkillsSummaryPipe],
  templateUrl: './application-details.html'
})
export class ApplicationDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private applicationService = inject(ApplicationService);

  application: JobApplication | undefined;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.application = this.applicationService.getApplicationById(id);
    }
  }
}
