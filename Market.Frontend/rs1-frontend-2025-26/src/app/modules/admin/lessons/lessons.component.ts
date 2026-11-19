import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { AbstractControl, FormBuilder, ValidationErrors } from '@angular/forms';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, Subject, switchMap, tap } from 'rxjs';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  LESSON_COLUMN_BY_SORT,
  LESSON_MODE_OPTIONS,
  LESSON_SORT_BY_COLUMN,
  LESSON_STATUS_OPTIONS,
  lessonModeKey,
  lessonStatusKey,
} from '../../../core/constants/lesson-constants';
import { LessonsApiService } from '../../../api-services/lessons/lessons-api.service';
import {
  LessonListItemDto,
  LessonMode,
  LessonStatus,
  ListLessonsRequest,
} from '../../../api-services/lessons/lessons-api.model';
import { parseWallClock, sarajevoNow } from '../../../api-services/lessons/lesson-time';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { ListTutorsQueryDto, ListTutorsRequest } from '../../../api-services/tutors/tutors-api.model';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import { ListStudentsQueryDto, ListStudentsRequest } from '../../../api-services/students/students-api.model';
import { SubjectsApiService } from '../../../api-services/subjects/subjects-api.service';
import { ListSubjectsQueryDto, ListSubjectsRequest } from '../../../api-services/subjects/subjects-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

const pad = (n: number): string => String(n).padStart(2, '0');

/** "From" after "To" is answered with 400 by the backend, so it is shown in the form and not sent. */
function dateRange(group: AbstractControl): ValidationErrors | null {
  const from = group.get('dateFrom')?.value as string | null;
  const to = group.get('dateTo')?.value as string | null;
  // yyyy-MM-dd strings compare correctly as text.
  return from && to && from > to ? { dateRange: true } : null;
}

/**
 * All lessons (admin, GET Lessons): backend paging, backend filters (live, debounced) and header sorting
 * on every sort field of the backend. The admin can cancel an upcoming Scheduled lesson, so that a tutor or
 * a student with upcoming lessons can be deleted afterwards.
 */
@Component({
  selector: 'app-admin-lessons',
  standalone: false,
  templateUrl: './lessons.component.html',
  styleUrl: './lessons.component.scss',
})
export class AdminLessonsComponent
  extends BaseListPagedComponent<LessonListItemDto, ListLessonsRequest>
  implements OnInit
{
  private api = inject(LessonsApiService);
  private tutorsApi = inject(TutorsApiService);
  private studentsApi = inject(StudentsApiService);
  private subjectsApi = inject(SubjectsApiService);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  displayedColumns: string[] = ['startTime', 'tutor', 'student', 'subject', 'duration', 'mode', 'status', 'actions'];

  readonly statusOptions = LESSON_STATUS_OPTIONS;
  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly statusKey = lessonStatusKey;
  readonly modeKey = lessonModeKey;

  tutors: ListTutorsQueryDto[] = [];
  students: ListStudentsQueryDto[] = [];
  subjects: ListSubjectsQueryDto[] = [];

  filterForm = this.fb.group(
    {
      search: [''],
      tutorId: [null as number | null],
      studentId: [null as number | null],
      subjectId: [null as number | null],
      status: [null as LessonStatus | null],
      mode: [null as LessonMode | null],
      // Native date inputs give "yyyy-MM-dd" strings, the format of DateFrom and DateTo (no Date, no time zone).
      dateFrom: [''],
      dateTo: [''],
    },
    { validators: dateRange }
  );

  /** Every reload goes through here; switchMap drops the response of an older request. */
  private reload$ = new Subject<void>();

  constructor() {
    super();
    this.request = new ListLessonsRequest();
    this.request.paging.pageSize = 10;
  }

  get sortColumn(): string {
    return LESSON_COLUMN_BY_SORT[this.request.sortBy] ?? 'startTime';
  }

  ngOnInit(): void {
    this.reload$
      .pipe(
        tap(() => this.startLoading()),
        switchMap(() =>
          this.api.list(this.request).pipe(
            catchError((err) => {
              this.stopLoading(this.translate.instant('LESSONS.ADMIN.ERROR_LOAD'));
              console.error('Load lessons error:', err);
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

    // Live filter: no search button, the list reloads while the user types or changes a control.
    this.filterForm.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged((a, b) => JSON.stringify(a) === JSON.stringify(b)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((value) => {
        // A range with "from" after "to" is shown in the form and not sent.
        if (this.filterForm.invalid) return;

        this.request.search = value.search?.trim() || null;
        this.request.tutorId = value.tutorId ?? null;
        this.request.studentId = value.studentId ?? null;
        this.request.subjectId = value.subjectId ?? null;
        this.request.status = value.status ?? null;
        this.request.mode = value.mode ?? null;
        this.request.dateFrom = value.dateFrom || null;
        this.request.dateTo = value.dateTo || null;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.loadFilterLists();
    this.initList();
  }

  protected loadPagedData(): void {
    this.reload$.next();
  }

  private loadFilterLists(): void {
    // Explicit requests: the backend default page size is 10 and there are more rows.
    this.tutorsApi.list(new ListTutorsRequest()).subscribe({
      next: (response) => (this.tutors = response.items),
      error: (err) => console.error('Load tutors error:', err),
    });
    this.studentsApi.list(new ListStudentsRequest()).subscribe({
      next: (response) => (this.students = response.items),
      error: (err) => console.error('Load students error:', err),
    });
    this.subjectsApi.list(new ListSubjectsRequest()).subscribe({
      next: (response) => (this.subjects = response.items),
      error: (err) => console.error('Load subjects error:', err),
    });
  }

  // === Sorting ===

  onSortChange(sort: Sort): void {
    // matSortDisableClear is set, so the direction is always 'asc' or 'desc'.
    this.request.sortBy = LESSON_SORT_BY_COLUMN[sort.active] ?? 'StartTime';
    this.request.sortDir = sort.direction === 'asc' ? 'asc' : 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  // === Filters ===

  onResetFilters(): void {
    // Emits valueChanges, which reloads the list after the debounce.
    this.filterForm.reset({
      search: '',
      tutorId: null,
      studentId: null,
      subjectId: null,
      status: null,
      mode: null,
      dateFrom: '',
      dateTo: '',
    });
  }

  get hasActiveFilter(): boolean {
    const v = this.filterForm.value;
    return !!(
      v.search?.trim() ||
      v.tutorId ||
      v.studentId ||
      v.subjectId ||
      (v.status ?? null) !== null ||
      (v.mode ?? null) !== null ||
      v.dateFrom ||
      v.dateTo
    );
  }

  // === Actions ===

  /** Only a Scheduled lesson that has not started (Sarajevo time). The backend checks it again. */
  canCancel(lesson: LessonListItemDto): boolean {
    const start = parseWallClock(lesson.startTime);
    return lesson.status === LessonStatus.Scheduled && !!start && start.getTime() > sarajevoNow().getTime();
  }

  onCancel(lesson: LessonListItemDto): void {
    this.dialogHelper
      .confirm('LESSONS.CANCEL.TITLE', 'LESSONS.CANCEL.ADMIN_MESSAGE', {
        subject: lesson.subjectName,
        tutor: lesson.tutorName,
        student: lesson.studentName,
        date: this.dateText(lesson),
      })
      .subscribe((result) => {
        if (result && result.button === DialogButton.YES) {
          this.performCancel(lesson);
        }
      });
  }

  private performCancel(lesson: LessonListItemDto): void {
    this.startLoading();

    this.api.cancel(lesson.id).subscribe({
      next: () => {
        this.dialogHelper.showSuccess('DIALOGS.TITLES.SUCCESS', 'LESSONS.CANCEL.SUCCESS').subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        console.error('Cancel lesson error:', err);
        // 404 and 409 (already started, not scheduled) messages come from the backend.
        this.dialogHelper
          .showError('DIALOGS.TITLES.ERROR', extractApiErrorMessage(err) ?? 'LESSONS.CANCEL.ERROR')
          .subscribe();
        // The lesson may have changed meanwhile.
        this.loadPagedData();
      },
    });
  }

  /** "dd.MM.yyyy HH:mm - HH:mm" of a lesson, for the dialogs. */
  private dateText(lesson: LessonListItemDto): string {
    const start = parseWallClock(lesson.startTime);
    const end = parseWallClock(lesson.endTime);
    if (!start || !end) {
      return '';
    }

    return `${pad(start.getDate())}.${pad(start.getMonth() + 1)}.${start.getFullYear()} ${pad(start.getHours())}:${pad(start.getMinutes())} - ${pad(end.getHours())}:${pad(end.getMinutes())}`;
  }
}
