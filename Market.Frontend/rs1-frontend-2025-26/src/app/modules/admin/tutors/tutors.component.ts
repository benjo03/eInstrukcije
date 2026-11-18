import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { ListTutorsQueryDto, ListTutorsRequest } from '../../../api-services/tutors/tutors-api.model';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { extractApiErrorMessage } from '../subjects/services/subject-form.service';
import { TutorEditComponent } from './tutor-edit/tutor-edit.component';
import { TUTOR_COLUMN_BY_SORT, TUTOR_SORT_BY_COLUMN } from './tutor-constants';

/** MinHourlyRate must not be greater than MaxHourlyRate (the backend answers 400 otherwise). */
function rateRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('minHourlyRate')?.value;
  const max = group.get('maxHourlyRate')?.value;
  return typeof min === 'number' && typeof max === 'number' && min > max ? { rateRange: true } : null;
}

@Component({
  selector: 'app-tutors',
  standalone: false,
  templateUrl: './tutors.component.html',
  styleUrl: './tutors.component.scss',
})
export class TutorsComponent
  extends BaseListPagedComponent<ListTutorsQueryDto, ListTutorsRequest>
  implements OnInit
{
  private api = inject(TutorsApiService);
  private citiesApi = inject(CitiesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = [
    'firstName',
    'lastName',
    'email',
    'city',
    'hourlyRate',
    'yearsOfExperience',
    'rating',
    'isLiveAvailable',
    'subjectCount',
    'actions',
  ];
  cities: ListCitiesQueryDto[] = [];

  filterForm = this.fb.group(
    {
      firstName: [''],
      lastName: [''],
      email: [''],
      cityId: [null as number | null],
      minHourlyRate: [null as number | null],
      maxHourlyRate: [null as number | null],
      isLiveAvailable: [null as boolean | null],
    },
    { validators: rateRange }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListTutorsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return TUTOR_COLUMN_BY_SORT[this.request.sortBy] ?? 'lastName';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.list(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('TUTORS.ERROR_LOAD'));
              console.error('Load tutors error:', err);
              return EMPTY;
            })
          )
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((response) => {
        this.handlePageResult(response);
        this.stopLoading();
      });

    // Live filter: no search button, the list reloads while the user types.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((value) => {
        // An invalid range (min > max, negative) is shown in the form and not sent to the backend.
        if (this.filterForm.invalid) return;

        this.request.firstName = value.firstName?.trim() || null;
        this.request.lastName = value.lastName?.trim() || null;
        this.request.email = value.email?.trim() || null;
        this.request.cityId = value.cityId ?? null;
        this.request.minHourlyRate = value.minHourlyRate ?? null;
        this.request.maxHourlyRate = value.maxHourlyRate ?? null;
        this.request.isLiveAvailable = value.isLiveAvailable ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadCities();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private loadCities(): void {
    // Explicit request: the backend default page size is 10 and there are more cities.
    this.citiesApi.list(new ListCitiesRequest()).subscribe({
      next: (response) => (this.cities = response.items),
      error: (err) => console.error('Load cities error:', err),
    });
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = TUTOR_SORT_BY_COLUMN[sort.active] ?? 'LastName';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      firstName: '',
      lastName: '',
      email: '',
      cityId: null,
      minHourlyRate: null,
      maxHourlyRate: null,
      isLiveAvailable: null,
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.firstName?.trim() ||
      v.lastName?.trim() ||
      v.email?.trim() ||
      v.cityId ||
      v.minHourlyRate !== null && v.minHourlyRate !== undefined ||
      v.maxHourlyRate !== null && v.maxHourlyRate !== undefined ||
      (v.isLiveAvailable ?? null) !== null
    );
  }

  // === Actions ===

  onEdit(tutor: ListTutorsQueryDto): void {
    this.dialog
      .open(TutorEditComponent, {
        width: '640px',
        maxWidth: '95vw',
        panelClass: 'tutor-dialog',
        autoFocus: true,
        data: { tutor },
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.tutor.showUpdateSuccess().subscribe();
          this.loadPagedData();
        }
      });
  }

  onDelete(tutor: ListTutorsQueryDto): void {
    this.dialogHelper.tutor.confirmDelete(`${tutor.firstName} ${tutor.lastName}`).subscribe((result) => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(tutor);
      }
    });
  }

  private performDelete(tutor: ListTutorsQueryDto): void {
    this.startLoading();

    this.api.delete(tutor.id).subscribe({
      next: () => {
        // Deleting the last row of a page: go back one page.
        if (this.items.length === 1 && this.request.paging.page > 1) {
          this.request.paging.page--;
        }
        this.dialogHelper.tutor.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Delete tutor error:', err);
        // 404 (already gone) and 409 messages come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'TUTORS.DIALOGS.ERROR_DELETE')
          .subscribe();
      },
    });
  }
}
