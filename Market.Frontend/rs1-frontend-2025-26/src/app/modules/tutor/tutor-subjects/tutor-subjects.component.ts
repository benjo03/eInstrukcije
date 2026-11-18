import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import { TutorSubjectsApiService } from '../../../api-services/tutor-subjects/tutor-subjects-api.service';
import {
  ListMyTutorSubjectsQueryDto,
  ListMyTutorSubjectsRequest,
} from '../../../api-services/tutor-subjects/tutor-subjects-api.model';
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import { ListSubjectsQueryDto, ListSubjectsRequest } from '../../../api-services/subjects/subjects-api.model';
import { CategoriesApiService } from '../../../api-services/categories/categories-api.service';
import { ListCategoriesQueryDto, ListCategoriesRequest } from '../../../api-services/categories/categories-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { TutorSubjectAddComponent } from './tutor-subject-add/tutor-subject-add.component';
import {
  difficultyLabelKey,
  TUTOR_SUBJECT_COLUMN_BY_SORT,
  TUTOR_SUBJECT_SORT_BY_COLUMN,
} from './tutor-subjects-constants';

/**
 * "My subjects" of the logged-in tutor (graded list screen): backend paging, backend filters
 * (Search, SubjectId, CategoryId), live filter and column-header sorting.
 * The old screen had no filters and no sort; it showed a paged list with a subject/category picker.
 */
@Component({
  selector: 'app-tutor-subjects',
  standalone: false,
  templateUrl: './tutor-subjects.component.html',
  styleUrl: './tutor-subjects.component.scss',
})
export class TutorSubjectsComponent
  extends BaseListPagedComponent<ListMyTutorSubjectsQueryDto, ListMyTutorSubjectsRequest>
  implements OnInit
{
  private api = inject(TutorSubjectsApiService);
  private subjectsApi = inject(SubjectsApiService);
  private categoriesApi = inject(CategoriesApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  readonly difficultyLabelKey = difficultyLabelKey;

  displayedColumns: string[] = ['subjectName', 'difficultyLevel', 'categoryName', 'actions'];
  subjects: ListSubjectsQueryDto[] = [];
  categories: ListCategoriesQueryDto[] = [];

  filterForm = this.fb.group({
    search: [''],
    subjectId: [null as number | null],
    // Disabled until a subject is chosen; then it lists the categories of that subject.
    categoryId: [{ value: null as number | null, disabled: true }],
  });

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListMyTutorSubjectsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return TUTOR_SUBJECT_COLUMN_BY_SORT[this.request.sortBy] ?? 'subjectName';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.listMy(this.request).pipe(
            catchError((err) => {
              this.stopLoading(extractApiErrorMessage(err) ?? this.translate.instant('TUTOR_PANEL.SUBJECTS.ERROR_LOAD'));
              console.error('Load my subjects error:', err);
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

    // The category select depends on the chosen subject.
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

    // Live filter: no search button, the list reloads while the user types or changes a select.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        // getRawValue: the category control is disabled while no subject is chosen.
        const v = this.filterForm.getRawValue();
        this.request.search = v.search?.trim() || null;
        this.request.subjectId = v.subjectId ?? null;
        this.request.categoryId = v.categoryId ?? null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadSubjects();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private loadSubjects(): void {
    // Explicit request: the backend default page size is 10 and there are more subjects.
    this.subjectsApi.list(new ListSubjectsRequest()).subscribe({
      next: (response) => (this.subjects = response.items),
      error: (err) => console.error('Load subjects error:', err),
    });
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = TUTOR_SUBJECT_SORT_BY_COLUMN[sort.active] ?? 'SubjectName';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({ search: '', subjectId: null, categoryId: null });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.getRawValue();
    return !!(v.search?.trim() || v.subjectId || v.categoryId);
  }

  // === Actions ===

  onAdd(): void {
    this.dialog
      .open(TutorSubjectAddComponent, {
        width: '560px',
        maxWidth: '95vw',
        panelClass: 'tutor-subject-dialog',
        autoFocus: true,
        data: { subjects: this.subjects },
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.tutorSubject.showAddSuccess().subscribe();
          this.loadPagedData();
        }
      });
  }

  onRemove(row: ListMyTutorSubjectsQueryDto): void {
    const name = row.categoryName ? `${row.subjectName} - ${row.categoryName}` : row.subjectName;

    this.dialogHelper.tutorSubject.confirmRemove(name).subscribe((result) => {
      if (result && result.button === DialogButton.DELETE) {
        this.performRemove(row);
      }
    });
  }

  private performRemove(row: ListMyTutorSubjectsQueryDto): void {
    this.startLoading();

    this.api.removeMy(row.id).subscribe({
      next: () => {
        // Removing the last row of a page: go back one page.
        if (this.items.length === 1 && this.request.paging.page > 1) {
          this.request.paging.page--;
        }
        this.dialogHelper.tutorSubject.showRemoveSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Remove my subject error:', err);
        // 403 (not yours) and 404 (already gone) messages come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'TUTOR_PANEL.SUBJECTS.DIALOGS.ERROR_REMOVE')
          .subscribe();
      },
    });
  }
}
