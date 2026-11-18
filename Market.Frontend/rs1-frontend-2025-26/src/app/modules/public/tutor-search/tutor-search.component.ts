import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { SearchTutorsQueryDto, SearchTutorsRequest } from '../../../api-services/tutors/tutors-api.model';
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import { ListSubjectsQueryDto, ListSubjectsRequest } from '../../../api-services/subjects/subjects-api.model';
import { CategoriesApiService } from '../../../api-services/categories/categories-api.service';
import { ListCategoriesQueryDto, ListCategoriesRequest } from '../../../api-services/categories/categories-api.model';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { duplicateSubjectNames, subjectLevelKey, TUTOR_SEARCH_PAGE_SIZE, TUTOR_SEARCH_SORT_OPTIONS } from './tutor-search-constants';
import { TutorProfileDialogComponent } from './tutor-profile-dialog/tutor-profile-dialog.component';

/** MinPrice must not be greater than MaxPrice (the backend answers 400 otherwise). */
function priceRange(group: AbstractControl): ValidationErrors | null {
  const min = group.get('minPrice')?.value;
  const max = group.get('maxPrice')?.value;
  return typeof min === 'number' && typeof max === 'number' && min > max ? { priceRange: true } : null;
}

/**
 * Public tutor search (anonymous). Backend paging, backend filters and sort, live filter.
 * The old screen (public/tutor-search) had the same filters, no paging, no sort and no name search.
 */
@Component({
  selector: 'app-tutor-search',
  standalone: false,
  templateUrl: './tutor-search.component.html',
  styleUrl: './tutor-search.component.scss',
})
export class TutorSearchComponent
  extends BaseListPagedComponent<SearchTutorsQueryDto, SearchTutorsRequest>
  implements OnInit
{
  private api = inject(TutorsApiService);
  private subjectsApi = inject(SubjectsApiService);
  private categoriesApi = inject(CategoriesApiService);
  private citiesApi = inject(CitiesApiService);
  private dialog = inject(MatDialog);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  readonly sortOptions = TUTOR_SEARCH_SORT_OPTIONS;
  readonly duplicateSubjectNames = duplicateSubjectNames;
  readonly subjectLevelKey = subjectLevelKey;

  subjects: ListSubjectsQueryDto[] = [];
  categories: ListCategoriesQueryDto[] = [];
  cities: ListCitiesQueryDto[] = [];

  filterForm = this.fb.group(
    {
      search: [''],
      subjectId: [null as number | null],
      categoryId: [{ value: null as number | null, disabled: true }],
      cityId: [null as number | null],
      minPrice: [null as number | null, [Validators.min(0)]],
      maxPrice: [null as number | null, [Validators.min(0)]],
      inPersonAvailable: [false],
      sortBy: ['Rating'],
      sortDir: ['desc' as 'asc' | 'desc'],
    },
    { validators: priceRange }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new SearchTutorsRequest();
    this.request.paging.pageSize = TUTOR_SEARCH_PAGE_SIZE;
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.search(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('TUTOR_SEARCH.ERROR_LOAD'));
              console.error('Search tutors error:', err);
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

    // The category list depends on the chosen subject.
    this.filterForm
      .get('subjectId')!
      .valueChanges.pipe(
        distinctUntilChanged(),
        switchMap((subjectId) => {
          const categoryControl = this.filterForm.get('categoryId')!;
          this.categories = [];
          // No event: the group emits right after this subscriber, with the cleared category.
          categoryControl.setValue(null, { emitEvent: false });
          if (!subjectId) {
            categoryControl.disable({ emitEvent: false });
            return EMPTY;
          }
          categoryControl.enable({ emitEvent: false });

          const categoriesRequest = new ListCategoriesRequest();
          categoriesRequest.subjectId = subjectId;
          return this.categoriesApi.list(categoriesRequest).pipe(
            catchError((err) => {
              console.error('Load categories error:', err);
              return EMPTY;
            })
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((response) => (this.categories = response.items));

    // Live filter: no search button, the list reloads while the user types or changes any control.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        // An invalid range (min > max, negative) is shown in the form and not sent to the backend.
        if (this.filterForm.invalid) return;

        this.applyFormToRequest();
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadLookups();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private applyFormToRequest(): void {
    // getRawValue: the category control is disabled while no subject is chosen.
    const v = this.filterForm.getRawValue();
    this.request.search = v.search?.trim() || null;
    this.request.subjectId = v.subjectId ?? null;
    this.request.categoryId = v.categoryId ?? null;
    this.request.cityId = v.cityId ?? null;
    this.request.minPrice = v.minPrice ?? null;
    this.request.maxPrice = v.maxPrice ?? null;
    // true = only tutors who give lessons in person; unchecked = no filter.
    this.request.inPersonAvailable = v.inPersonAvailable ? true : null;
    this.request.sortBy = v.sortBy ?? 'Rating';
    this.request.sortDir = v.sortDir === 'asc' ? 'asc' : 'desc';
  }

  private loadLookups(): void {
    // Explicit requests: the backend default page size is 10 and there are more rows.
    this.subjectsApi.list(new ListSubjectsRequest()).subscribe({
      next: (response) => (this.subjects = response.items),
      error: (err) => console.error('Load subjects error:', err),
    });
    this.citiesApi.list(new ListCitiesRequest()).subscribe({
      next: (response) => (this.cities = response.items),
      error: (err) => console.error('Load cities error:', err),
    });
  }

  // === Sorting ===

  get sortDir(): 'asc' | 'desc' {
    return this.filterForm.value.sortDir === 'asc' ? 'asc' : 'desc';
  }

  toggleSortDir(): void {
    this.filterForm.patchValue({ sortDir: this.sortDir === 'asc' ? 'desc' : 'asc' });
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      subjectId: null,
      categoryId: null,
      cityId: null,
      minPrice: null,
      maxPrice: null,
      inPersonAvailable: false,
      sortBy: 'Rating',
      sortDir: 'desc',
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.getRawValue();
    return !!(
      v.search?.trim() ||
      v.subjectId ||
      v.categoryId ||
      v.cityId ||
      (v.minPrice !== null && v.minPrice !== undefined) ||
      (v.maxPrice !== null && v.maxPrice !== undefined) ||
      v.inPersonAvailable
    );
  }

  // === Actions ===

  onOpenProfile(tutor: SearchTutorsQueryDto): void {
    this.dialog.open(TutorProfileDialogComponent, {
      width: '560px',
      maxWidth: '95vw',
      panelClass: 'tutor-profile-dialog',
      autoFocus: false,
      data: { tutorId: tutor.id },
    });
  }

  trackById(_: number, tutor: SearchTutorsQueryDto): number {
    return tutor.id;
  }
}
