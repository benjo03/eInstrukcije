import {Component, Input} from '@angular/core';
import {BaseListPagedComponent} from '../../../../core/components/base-classes/base-list-paged-component';

@Component({
  selector: 'app-fit-paginator-bar',
  standalone: false,
  templateUrl: './fit-paginator-bar.component.html',
  styleUrl: './fit-paginator-bar.component.scss',
})
export class FitPaginatorBarComponent {
  // ViewModel je bilo koja komponenta koja nasljeđuje BaseListPagedComponent
  @Input({ required: true }) vm!: BaseListPagedComponent<any, any>;

  // Plural key for the "records" word (Bosnian: 1 zapis / 2 zapisa; English: 1 record / 2 records).
  get recordsKey(): string {
    const n = Math.abs(this.vm.totalItems ?? 0);
    return n % 10 === 1 && n % 100 !== 11 ? 'PAGINATOR.RECORDS_ONE' : 'PAGINATOR.RECORDS_OTHER';
  }
}
