import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormControl, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { MatAutocompleteSelectedEvent } from '@angular/material/autocomplete';
import { TranslateService } from '@ngx-translate/core';
import { catchError, debounceTime, distinctUntilChanged, EMPTY, filter, of, Subject, switchMap, tap } from 'rxjs';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { extractApiErrorMessage } from '../../../../core/models/api-error';
import { LESSON_MODE_OPTIONS } from '../../../../core/constants/lesson-constants';
import { LESSON_TIME_ERROR_KEYS, lessonTimes } from '../../../../core/validators/lesson-validation';
import { LessonsApiService } from '../../../../api-services/lessons/lessons-api.service';
import {
  CreateLessonCommand,
  LessonMode,
  ListTutorBusySlotsRequest,
} from '../../../../api-services/lessons/lessons-api.model';
import { addDays, formatDateOnly, sarajevoNow, startOfWeekMonday } from '../../../../api-services/lessons/lesson-time';
import { TutorsApiService } from '../../../../api-services/tutors/tutors-api.service';
import {
  GetTutorPublicProfileQueryDto,
  SearchTutorsQueryDto,
  SearchTutorsRequest,
} from '../../../../api-services/tutors/tutors-api.model';
import { duplicateSubjectNames, subjectLevelKey } from '../../../public/tutor-search/tutor-search-constants';
import { ScheduleRange, ScheduleSlotSelection } from '../week-schedule/week-schedule.models';

export interface BookLessonDialogData {
  /** Tutor chosen before (public tutor profile). Without it the dialog asks for a tutor first. */
  tutorId?: number | null;
}

interface SubjectOption {
  id: number;
  label: string;
}

/**
 * Booking dialog (student): tutor (only when not given), subject (only subjects the tutor teaches),
 * mode (InPerson only when the tutor is live-available) and the time picked on app-week-schedule.
 * The week grid greys out the busy slots of the tutor (GET Lessons/tutor/{id}/busy-slots, at most 14 days,
 * so one week is loaded and reloaded when the week changes).
 * Closes with `true` after the lesson was created.
 */
@Component({
  selector: 'app-book-lesson-dialog',
  standalone: false,
  templateUrl: './book-lesson-dialog.component.html',
  styleUrl: './book-lesson-dialog.component.scss',
})
export class BookLessonDialogComponent extends BaseComponent implements OnInit {
  private dialogRef = inject(MatDialogRef<BookLessonDialogComponent, boolean>);
  private data = inject<BookLessonDialogData | null>(MAT_DIALOG_DATA, { optional: true });
  private tutorsApi = inject(TutorsApiService);
  private lessonsApi = inject(LessonsApiService);
  private translate = inject(TranslateService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);

  readonly modeOptions = LESSON_MODE_OPTIONS;
  readonly LessonMode = LessonMode;

  /** true when the tutor was given by the caller and cannot be changed. */
  readonly tutorFixed = !!this.data?.tutorId;

  tutor: GetTutorPublicProfileQueryDto | null = null;
  subjectOptions: SubjectOption[] = [];

  // Tutor picker (only without a given tutor): live search, no button.
  tutorSearch = new FormControl<string | SearchTutorsQueryDto>('', { nonNullable: true });
  tutorOptions: SearchTutorsQueryDto[] = [];

  form = this.fb.group(
    {
      subjectId: [null as number | null, Validators.required],
      mode: [LessonMode.Online as LessonMode | null, Validators.required],
      startTime: [null as string | null],
      endTime: [null as string | null],
    },
    { validators: lessonTimes }
  );

  /** Monday of the week shown on the grid, and the tutor's booked ranges in that week. */
  weekStart: Date = startOfWeekMonday(sarajevoNow());
  busy: ScheduleRange[] = [];
  busyError: string | null = null;

  serverError: string | null = null;
  isSaving = false;

  private reloadBusy$ = new Subject<void>();

  ngOnInit(): void {
    this.reloadBusy$
      .pipe(
        filter(() => !!this.tutor),
        switchMap(() => {
          this.busyError = null;
          const request = new ListTutorBusySlotsRequest(
            formatDateOnly(this.weekStart),
            formatDateOnly(addDays(this.weekStart, 6))
          );
          request.paging.pageSize = 500;

          return this.lessonsApi.listTutorBusySlots(this.tutor!.id, request).pipe(
            catchError((err) => {
              console.error('Load busy slots error:', err);
              this.busy = [];
              this.busyError = extractApiErrorMessage(err) ?? this.translate.instant('LESSONS.BOOK.ERROR_BUSY');
              return EMPTY;
            })
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((response) => {
        this.busy = response.items.map((slot) => ({ start: slot.startTime, end: slot.endTime }));
      });

    if (this.data?.tutorId) {
      this.loadTutor(this.data.tutorId);
    } else {
      this.tutorSearch.valueChanges
        .pipe(
          filter((value): value is string => typeof value === 'string'),
          debounceTime(300),
          distinctUntilChanged(),
          switchMap((text) => {
            const request = new SearchTutorsRequest();
            request.search = text.trim() || null;
            request.sortBy = 'Name';
            request.sortDir = 'asc';
            request.paging.pageSize = 20;

            return this.tutorsApi.search(request).pipe(
              catchError((err) => {
                console.error('Search tutors error:', err);
                return of(null);
              })
            );
          }),
          takeUntilDestroyed(this.destroyRef)
        )
        .subscribe((response) => (this.tutorOptions = response?.items ?? []));

      this.tutorSearch.setValue('');
    }
  }

  tutorLabel = (value: string | SearchTutorsQueryDto | null): string =>
    value && typeof value !== 'string' ? `${value.firstName} ${value.lastName}` : '';

  onTutorSelected(event: MatAutocompleteSelectedEvent): void {
    const picked = event.option.value as SearchTutorsQueryDto;
    this.loadTutor(picked.id);
  }

  private loadTutor(tutorId: number): void {
    this.startLoading();
    this.tutor = null;
    this.serverError = null;
    this.busy = [];

    this.tutorsApi.getPublic(tutorId).subscribe({
      next: (tutor) => {
        this.tutor = tutor;
        this.buildSubjectOptions(tutor);
        // New tutor: clear the subject and the chosen time, and fall back to Online when the tutor is not live.
        this.form.reset({ subjectId: null, mode: LessonMode.Online, startTime: null, endTime: null });
        this.reloadBusy$.next();
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load tutor error:', err);
        const key = err?.status === 404 ? 'TUTOR_SEARCH.PROFILE.NOT_FOUND' : 'TUTOR_SEARCH.PROFILE.ERROR_LOAD';
        this.stopLoading(this.translate.instant(key));
      },
    });
  }

  /** One option per subject (the public profile has one row per subject and category). */
  private buildSubjectOptions(tutor: GetTutorPublicProfileQueryDto): void {
    const unique = new Map<number, { id: number; name: string; level: string }>();
    for (const s of tutor.subjects) {
      unique.set(s.subjectId, { id: s.subjectId, name: s.subjectName, level: s.difficultyLevel });
    }
    const duplicates = duplicateSubjectNames([...unique.values()].map((s) => ({ id: s.id, name: s.name })));

    this.subjectOptions = [...unique.values()].map((s) => ({
      id: s.id,
      label: duplicates.has(s.name) ? `${s.name} (${this.translate.instant(subjectLevelKey(s.level))})` : s.name,
    }));
  }

  // === Calendar ===

  onWeekChange(monday: Date): void {
    this.weekStart = monday;
    this.reloadBusy$.next();
  }

  onSlotSelect(selection: ScheduleSlotSelection): void {
    this.form.patchValue({ startTime: selection.start, endTime: selection.end });
    this.form.markAllAsTouched();
  }

  /** Translation keys (with params) of the time errors, shown under the calendar once a time was picked. */
  get timeErrors(): { key: string; params: unknown }[] {
    const errors = this.form.errors;
    if (!errors || errors['timesRequired']) {
      return [];
    }

    return Object.keys(errors)
      .filter((code) => LESSON_TIME_ERROR_KEYS[code])
      .map((code) => ({ key: LESSON_TIME_ERROR_KEYS[code], params: errors[code] === true ? {} : errors[code] }));
  }

  get canSubmit(): boolean {
    return !!this.tutor && !this.isSaving && this.form.valid;
  }

  // === Actions ===

  onSubmit(): void {
    if (!this.tutor || this.isSaving) {
      return;
    }

    // Re-check: "in the future" depends on the time of the click, not only on the time the slot was picked.
    this.form.updateValueAndValidity();
    this.form.markAllAsTouched();

    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    const payload: CreateLessonCommand = {
      tutorId: this.tutor.id,
      subjectId: value.subjectId!,
      startTime: value.startTime!,
      endTime: value.endTime!,
      mode: value.mode!,
    };

    this.isSaving = true;
    this.serverError = null;

    this.lessonsApi.create(payload).subscribe({
      next: () => {
        this.isSaving = false;
        this.dialogRef.close(true);
      },
      error: (err) => {
        this.isSaving = false;
        console.error('Book lesson error:', err);
        // 400 (rules), 404 (tutor gone) and 409 (subject not taught, not live, overlap) texts come from the backend.
        this.serverError = extractApiErrorMessage(err) ?? this.translate.instant('LESSONS.BOOK.ERROR_CREATE');

        if (err?.status === 409) {
          // Somebody may have booked the slot meanwhile.
          this.reloadBusy$.next();
        }
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
