import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../../../core/models/api-error';
import { TutorSubjectsApiService } from '../../../../api-services/tutor-subjects/tutor-subjects-api.service';
import { AddMyTutorSubjectCommand } from '../../../../api-services/tutor-subjects/tutor-subjects-api.model';
import {
  ListSubjectsCategoryDto,
  ListSubjectsQueryDto,
} from '../../../../api-services/subjects/subjects-api.model';
import { difficultyLabelKey } from '../tutor-subjects-constants';

export interface TutorSubjectAddDialogData {
  /** All subjects with their categories (already loaded by the list screen). */
  subjects: ListSubjectsQueryDto[];
}

/**
 * Add a subject to my subjects: choose a subject, then optional categories of that subject.
 * No category chosen = the whole subject (AddMyTutorSubjectCommand.categoryIds empty).
 */
@Component({
  selector: 'app-tutor-subject-add',
  standalone: false,
  templateUrl: './tutor-subject-add.component.html',
  styleUrl: './tutor-subject-add.component.scss',
})
export class TutorSubjectAddComponent extends BaseFormComponent<AddMyTutorSubjectCommand> implements OnInit {
  private dialogRef = inject(MatDialogRef<TutorSubjectAddComponent>);
  private data = inject<TutorSubjectAddDialogData>(MAT_DIALOG_DATA);
  private api = inject(TutorSubjectsApiService);
  private fb = inject(FormBuilder);

  readonly difficultyLabelKey = difficultyLabelKey;

  subjects: ListSubjectsQueryDto[] = [];
  categories: ListSubjectsCategoryDto[] = [];
  /** Message from the backend (404, 409 already added, 400 / 409 category not in the subject). */
  serverError: string | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.subjects = this.data.subjects;

    // Same rule as AddMyTutorSubjectCommandValidator: SubjectId > 0; category ids optional.
    this.form = this.fb.group({
      subjectId: [null as number | null, [Validators.required, Validators.min(1)]],
      categoryIds: [[] as number[]],
    });

    // The categories belong to the chosen subject: changing the subject clears the chosen categories.
    this.form.get('subjectId')!.valueChanges.subscribe((subjectId: number | null) => {
      this.categories = this.subjects.find((s) => s.id === subjectId)?.categories ?? [];
      this.form.get('categoryIds')!.setValue([]);
      this.serverError = null;
    });

    this.initForm(false);
  }

  /** Not used: there is no edit mode. */
  protected loadData(): void {}

  protected save(): void {
    const payload: AddMyTutorSubjectCommand = {
      subjectId: Number(this.form.value.subjectId),
      categoryIds: this.form.value.categoryIds ?? [],
    };

    this.isSaving = true;
    this.serverError = null;

    this.api.addMy(payload).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
        console.error('Add my subject error:', err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }
}
