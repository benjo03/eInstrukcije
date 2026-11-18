import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import {
  ListSubjectsQueryDto,
  ListSubjectsRequest,
} from '../../../api-services/subjects/subjects-api.model';
import { CategoriesApiService } from '../../../api-services/categories/categories-api.service';
import {
  ListCategoriesQueryDto,
  ListCategoriesRequest,
} from '../../../api-services/categories/categories-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { SubjectUpsertComponent } from './subject-upsert/subject-upsert.component';
import { SUBJECT_DIFFICULTY_LEVELS } from './subject-difficulty-levels';
import { extractApiErrorMessage } from './services/subject-form.service';

/** Table column id -> backend SortBy value (ListSubjectsQuery.SortByName / SortByDifficultyLevel). */
const SORT_BY_COLUMN: Record<string, string> = {
  name: 'Name',
  difficultyLevel: 'DifficultyLevel',
  tutorCount: 'TutorCount',
};

/** Backend SortBy value -> table column id. */
const COLUMN_BY_SORT: Record<string, string> = Object.fromEntries(
  Object.entries(SORT_BY_COLUMN).map(([column, sortBy]) => [sortBy, column])
);

@Component({
  selector: 'app-subjects',
  standalone: false,
  templateUrl: './subjects.component.html',
  styleUrl: './subjects.component.scss',
})
export class SubjectsComponent
  extends BaseListPagedComponent<ListSubjectsQueryDto, ListSubjectsRequest>
  implements OnInit
{
  private api = inject(SubjectsApiService);
  private categoriesApi = inject(CategoriesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  readonly difficultyLevels = SUBJECT_DIFFICULTY_LEVELS;
  displayedColumns: string[] = ['name', 'difficultyLevel', 'description', 'categories', 'tutorCount', 'actions'];
  categories: ListCategoriesQueryDto[] = [];

  filterForm = this.fb.group({
    name: [''],
    difficultyLevel: [null as string | null],
    categoryId: [null as number | null],
    hasDescription: [null as boolean | null],
    // Backend: MinTutors >= 0.
    minTutors: [null as number | null, [Validators.min(0)]],
  });

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListSubjectsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return COLUMN_BY_SORT[this.request.sortBy] ?? 'name';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.list(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('SUBJECTS.ERROR_LOAD'));
              console.error('Load subjects error:', err);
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
        // A negative MinTutors is shown in the form and not sent (the backend answers 400).
        if (this.filterForm.invalid) return;

        this.request.name = value.name?.trim() || null;
        this.request.difficultyLevel = value.difficultyLevel ?? null;
        this.request.categoryId = value.categoryId ?? null;
        this.request.hasDescription = value.hasDescription ?? null;
        this.request.minTutors = value.minTutors ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadCategories();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private loadCategories(): void {
    // Explicit request: the backend default page size is 10 and there are more categories.
    this.categoriesApi.list(new ListCategoriesRequest()).subscribe({
      next: (response) => (this.categories = response.items),
      error: (err) => console.error('Load categories error:', err),
    });
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = SORT_BY_COLUMN[sort.active] ?? 'Name';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({ name: '', difficultyLevel: null, categoryId: null, hasDescription: null, minTutors: null });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(v.name?.trim() || v.difficultyLevel || v.categoryId || (v.hasDescription ?? null) !== null || (v.minTutors ?? null) !== null);
  }

  // === CRUD actions ===

  onCreate(): void {
    this.dialog
      .open(SubjectUpsertComponent, {
        width: '560px',
        maxWidth: '90vw',
        panelClass: 'subject-dialog',
        autoFocus: true,
        data: { mode: 'create' },
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.subject.showCreateSuccess().subscribe();
          this.loadPagedData();
        }
      });
  }

  onEdit(subject: ListSubjectsQueryDto): void {
    this.dialog
      .open(SubjectUpsertComponent, {
        width: '560px',
        maxWidth: '90vw',
        panelClass: 'subject-dialog',
        autoFocus: true,
        data: { mode: 'edit', subjectId: subject.id },
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.subject.showUpdateSuccess().subscribe();
          this.loadPagedData();
        }
      });
  }

  onDelete(subject: ListSubjectsQueryDto): void {
    this.dialogHelper.subject.confirmDelete(subject.name).subscribe((result) => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(subject);
      }
    });
  }

  private performDelete(subject: ListSubjectsQueryDto): void {
    this.startLoading();

    this.api.delete(subject.id).subscribe({
      next: () => {
        // Deleting the last row of a page: go back one page.
        if (this.items.length === 1 && this.request.paging.page > 1) {
          this.request.paging.page--;
        }
        this.dialogHelper.subject.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Delete subject error:', err);
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'SUBJECTS.DIALOGS.ERROR_DELETE')
          .subscribe();
      },
    });
  }
}
