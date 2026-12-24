import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'runtimeFormat',
  standalone: true
})
export class RuntimeFormatPipe implements PipeTransform {
  transform(minutes: number | null | undefined): string {
    if (!minutes || minutes <= 0) {
      return 'N/A';
    }
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;

    if (hrs === 0) {
      return `${mins} ${mins === 1 ? 'min' : 'mins'}`;
    }
    const hrLabel = hrs === 1 ? '1 hr' : `${hrs} hrs`;
    if (mins === 0) {
      return hrLabel;
    }
    return `${hrLabel} ${mins} ${mins === 1 ? 'min' : 'mins'}`;
  }
}
