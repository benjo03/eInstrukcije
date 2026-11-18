import { Pipe, PipeTransform } from '@angular/core';
import { environment } from '../../../../environments/environment';

/**
 * Turns a relative backend URL (for example "/uploads/images/x.png") into a full URL.
 * The host comes from environment.apiUrl only.
 */
@Pipe({
  name: 'apiUrl',
  standalone: false
})
export class ApiUrlPipe implements PipeTransform {
  transform(url: string | null | undefined): string {
    if (!url) {
      return '';
    }
    return `${environment.apiUrl}${url.startsWith('/') ? '' : '/'}${url}`;
  }
}
