
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'descriptionShort',
  standalone: false
})
export class DescriptionShortPipe implements PipeTransform {

  transform(value: string, limit: number = 90): string {
    if (!value) {
      return '';
    }

    if (value.length <= limit) {
      return value;
    }

    return value.substring(0, limit).trim() + '...';
  }
}
