import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { SubjectsApiService } from '../../../../api-services/subjects/subjects-api.service';
import {
  CreateSubjectCommand,
  GetSubjectByIdQueryDto,
  UpdateSubjectCommand,
} from '../../../../api-services/subjects/subjects-api.model';
import { CategoriesApiService } from '../../../../api-services/categories/categories-api.service';
import {
  ListCategoriesQueryDto,
  ListCategoriesRequest,
} from '../../../../api-services/categories/categories-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { SUBJECT_DIFFICULTY_LEVELS } from '../subject-difficulty-levels';
import {
  extractApiErrorMessage,
  FormErrorMessage,
  SUBJECT_LIMITS,
  SubjectFormService,
} from '../services/subject-form.service';

export interface SubjectDialogData {
  mode: 'create' | 'edit';
  subjectId?: number;
}

@Component({
  selector: 'app-subject-upsert',
  standalone: false,
  templateUrl: './subject-upsert.component.html',
  styleUrl: './subject-upsert.component.scss',
  providers: [SubjectFormService],
})
export class SubjectUpsertComponent extends BaseFormComponent<GetSubjectByIdQueryDto> implements OnInit {
  private dialogRef = inject(MatDialogRef<SubjectUpsertComponent>);
  private data = inject<SubjectDialogData>(MAT_DIALOG_DATA);
  private api = inject(SubjectsApiService);
  private categoriesApi = inject(CategoriesApiService);
  private formService = inject(SubjectFormService);

  readonly limits = SUBJECT_LIMITS;
  readonly difficultyLevels = SUBJECT_DIFFICULTY_LEVELS;

  categories: ListCategoriesQueryDto[] = [];
  /** Message from the backend (400 validation, 409 conflict, 404 unknown category) shown above the buttons. */
  serverError: string | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.form = this.formService.createSubjectForm();
    this.loadCategories();
    this.initForm(this.data.mode === 'edit');
  }

  private loadCategories(): void {
    // Explicit request: the backend default page size is 10.
    this.categoriesApi.list(new ListCategoriesRequest()).subscribe({
      next: (response) => (this.categories = response.items),
      error: (err) => console.error('Load categories error:', err),
    });
  }

  protected loadData(): void {
    if (!this.data.subjectId) return;

    this.startLoading();
    this.api.getById(this.data.subjectId).subscribe({
      next: (subject) => {
        this.model = subject;
        this.form = this.formService.createSubjectForm(subject);
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load subject error:', err);
        this.stopLoading();
        this.dialogRef.close(false);
      },
    });
  }

  protected save(): void {
    const value = this.form.value;
    const payload: CreateSubjectCommand | UpdateSubjectCommand = {
      name: value.name.trim(),
      description: value.description?.trim() || null,
      difficultyLevel: value.difficultyLevel,
      categoryIds: value.categoryIds ?? [],
    };

    this.isSaving = true;
    this.serverError = null;

    if (this.isEditMode && this.data.subjectId) {
      this.api.update(this.data.subjectId, payload).subscribe({
        next: () => this.dialogRef.close(true),
        error: (err) => this.handleSaveError(err),
      });
    } else {
      this.api.create(payload).subscribe({
        next: () => this.dialogRef.close(true),
        error: (err) => this.handleSaveError(err),
      });
    }
  }

  private handleSaveError(err: any): void {
    this.isSaving = false;
    this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
    console.error('Save subject error:', err);
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  error(controlName: string): FormErrorMessage | null {
    return this.formService.getError(this.form, controlName);
  }
}
