import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import {
  EducationLevel,
  ListStudentsQueryDto,
  ListStudentsRequest,
  PreferredLessonMode,
} from '../../../api-services/students/students-api.model';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { extractApiErrorMessage } from '../subjects/services/subject-form.service';
import { integer } from '../../../core/validators/tutor-validation';
import { maxGradeFor, STUDENT_LIMITS } from '../../../core/validators/student-validation';
import { StudentEditComponent } from './student-edit/student-edit.component';
import {
  EDUCATION_LEVEL_OPTIONS,
  educationLevelKey,
  PREFERRED_MODE_OPTIONS,
  preferredModeKey,
  STUDENT_COLUMN_BY_SORT,
  STUDENT_SORT_BY_COLUMN,
} from '../../../core/constants/student-constants';

/**
 * A grade above the maximum of the chosen level (for example grade 7 and high school) is answered with 400
 * by the backend, so it is shown in the form and not sent.
 */
function gradeMatchesLevel(group: AbstractControl): ValidationErrors | null {
  const grade = group.get('grade')?.value;
  const level = group.get('educationLevel')?.value;
  if (typeof grade !== 'number' || level === null || level === undefined) return null;
  return grade > maxGradeFor(level) ? { gradeLevel: { max: maxGradeFor(level) } } : null;
}

@Component({
  selector: 'app-students',
  standalone: false,
  templateUrl: './students.component.html',
  styleUrl: './students.component.scss',
})
export class StudentsComponent
  extends BaseListPagedComponent<ListStudentsQueryDto, ListStudentsRequest>
  implements OnInit
{
  private api = inject(StudentsApiService);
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
    'educationLevel',
    'grade',
    'preferredMode',
    'actions',
  ];
  cities: ListCitiesQueryDto[] = [];

  readonly levelOptions = EDUCATION_LEVEL_OPTIONS;
  readonly modeOptions = PREFERRED_MODE_OPTIONS;
  readonly levelKey = educationLevelKey;
  readonly modeKey = preferredModeKey;
  readonly minGrade = STUDENT_LIMITS.minGrade;
  readonly maxGradeAny = STUDENT_LIMITS.maxElementaryGrade;

  filterForm = this.fb.group(
    {
      search: [''],
      grade: [null as number | null, [integer, Validators.min(STUDENT_LIMITS.minGrade), Validators.max(STUDENT_LIMITS.maxElementaryGrade)]],
      educationLevel: [null as EducationLevel | null],
      cityId: [null as number | null],
      preferredMode: [null as PreferredLessonMode | null],
    },
    { validators: gradeMatchesLevel }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListStudentsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return STUDENT_COLUMN_BY_SORT[this.request.sortBy] ?? 'lastName';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.list(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('STUDENTS.ERROR_LOAD'));
              console.error('Load students error:', err);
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
        // An invalid grade (outside 1 to 9, or above the maximum of the level) is shown in the form and not sent.
        if (this.filterForm.invalid) return;

        this.request.search = value.search?.trim() || null;
        this.request.grade = value.grade ?? null;
        this.request.educationLevel = value.educationLevel ?? null;
        this.request.cityId = value.cityId ?? null;
        this.request.preferredMode = value.preferredMode ?? null;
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
    this.request.sortBy = STUDENT_SORT_BY_COLUMN[sort.active] ?? 'LastName';
    this.request.sortDir = sort.direction === 'desc' ? 'desc' : 'asc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      grade: null,
      educationLevel: null,
      cityId: null,
      preferredMode: null,
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      (v.grade ?? null) !== null ||
      (v.educationLevel ?? null) !== null ||
      v.cityId ||
      (v.preferredMode ?? null) !== null
    );
  }

  // === Actions ===

  onEdit(student: ListStudentsQueryDto): void {
    this.dialog
      .open(StudentEditComponent, {
        width: '640px',
        maxWidth: '95vw',
        panelClass: 'student-dialog',
        autoFocus: true,
        data: { student },
      })
      .afterClosed()
      .subscribe((success: boolean) => {
        if (success) {
          this.dialogHelper.student.showUpdateSuccess().subscribe();
          this.loadPagedData();
        }
      });
  }

  onDelete(student: ListStudentsQueryDto): void {
    this.dialogHelper.student.confirmDelete(`${student.firstName} ${student.lastName}`).subscribe((result) => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(student);
      }
    });
  }

  private performDelete(student: ListStudentsQueryDto): void {
    this.startLoading();

    this.api.delete(student.id).subscribe({
      next: () => {
        // Deleting the last row of a page: go back one page.
        if (this.items.length === 1 && this.request.paging.page > 1) {
          this.request.paging.page--;
        }
        this.dialogHelper.student.showDeleteSuccess().subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Delete student error:', err);
        // 404 (already gone) and 409 messages come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'STUDENTS.DIALOGS.ERROR_DELETE')
          .subscribe();
      },
    });
  }
}
