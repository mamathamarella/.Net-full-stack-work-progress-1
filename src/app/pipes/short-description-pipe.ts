
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'shortDescription',
  standalone: false
})
export class ShortDescriptionPipe implements PipeTransform {

  transform(
    description: string | null | undefined,
    limit: number = 120
  ): string {
    if (!description) return 'Description unavailable';

    const plainText = description.replace(/<[^>]*>/g, '').trim();

    if (plainText.length <= limit) return plainText;

    return plainText.substring(0, limit).trimEnd() + '...';
  }
}
