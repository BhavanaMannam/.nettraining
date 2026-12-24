import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: true
})
export class ShortDescriptionPipe implements PipeTransform {
  transform(htmlText: string | null | undefined, maxLength: number = 120): string {
    if (!htmlText) {
      return 'No description available.';
    }
    const plainText = htmlText.replace(/<[^>]*>/g, '').trim();
    if (plainText.length <= maxLength) {
      return plainText;
    }
    return plainText.slice(0, maxLength).trimEnd() + '...';
  }
}
