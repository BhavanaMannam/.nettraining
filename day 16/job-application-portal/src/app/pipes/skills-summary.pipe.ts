import { Pipe, PipeTransform } from '@angular/core';
import { SkillItem } from '../models/application.model';

@Pipe({
  name: 'skillsSummary',
  standalone: true
})
export class SkillsSummaryPipe implements PipeTransform {
  transform(skills: SkillItem[] | null | undefined): string {
    if (!skills || skills.length === 0) {
      return 'No skills listed';
    }
    return skills.map(s => `${s.skillName} (${s.proficiencyLevel})`).join(', ');
  }
}
