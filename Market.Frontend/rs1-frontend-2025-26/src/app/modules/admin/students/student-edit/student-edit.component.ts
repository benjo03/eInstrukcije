import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { StudentsApiService } from '../../../../api-services/students/students-api.service';
import { ListStudentsQueryDto, UpdateStudentCommand } from '../../../../api-services/students/students-api.model';
import { CitiesApiService } from '../../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../../api-services/cities/cities-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../subjects/services/subject-form.service';
import {
  FormErrorMessage,
  TUTOR_GENDERS,
  TUTOR_LIMITS,
  TutorGenderOption,
} from '../../../../core/validators/tutor-validation';
import { maxGradeFor, STUDENT_LIMITS } from '../../../../core/validators/student-validation';
import { EDUCATION_LEVEL_OPTIONS, PREFERRED_MODE_OPTIONS } from '../../../../core/constants/student-constants';
import { StudentFormService } from '../services/student-form.service';

export interface StudentEditDialogData {
  student: ListStudentsQueryDto;
}

@Component({
  selector: 'app-student-edit',
  standalone: false,
  templateUrl: './student-edit.component.html',
  styleUrl: './student-edit.component.scss',
  providers: [StudentFormService],
})
export class StudentEditComponent extends BaseFormComponent<ListStudentsQueryDto> implements OnInit {
  private dialogRef = inject(MatDialogRef<StudentEditComponent>);
  private data = inject<StudentEditDialogData>(MAT_DIALOG_DATA);
  private api = inject(StudentsApiService);
  private citiesApi = inject(CitiesApiService);
  private formService = inject(StudentFormService);

  /** Name, email, gender and phone limits are the same for every user (UserFieldRules). */
  readonly limits = TUTOR_LIMITS;
  readonly studentLimits = STUDENT_LIMITS;
  readonly levelOptions = EDUCATION_LEVEL_OPTIONS;
  readonly modeOptions = PREFERRED_MODE_OPTIONS;

  genders: TutorGenderOption[] = [...TUTOR_GENDERS];
  cities: ListCitiesQueryDto[] = [];
  /** Message from the backend (400 validation, 404, 409 duplicate email) shown above the buttons. */
  serverError: string | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.model = this.data.student;
    this.form = this.formService.createStudentForm(this.data.student);

    // A student whose stored gender is not one of the two options keeps it as an extra option, so the select is never empty.
    const gender = this.data.student.gender;
    if (gender && !this.genders.some((g) => g.value === gender)) {
      this.genders.push({ value: gender, labelKey: gender });
    }

    this.loadCities();
    this.initForm(true);
  }

  /** Upper end of the grade range for the level that is selected now (hint text). */
  get maxGrade(): number {
    return maxGradeFor(this.form.get('educationLevel')?.value);
  }

  private loadCities(): void {
    // Explicit request: the backend default page size is 10 and there are more cities.
    this.citiesApi.list(new ListCitiesRequest()).subscribe({
      next: (response) => (this.cities = response.items),
      error: (err) => console.error('Load cities error:', err),
    });
  }

  /** The row from the list already holds every field, so there is nothing to load. */
  protected loadData(): void {}

  protected save(): void {
    const v = this.form.value;
    const payload: UpdateStudentCommand = {
      firstName: v.firstName.trim(),
      lastName: v.lastName.trim(),
      email: v.email.trim(),
      gender: v.gender,
      age: Number(v.age),
      phoneNumber: v.phoneNumber.trim(),
      cityId: Number(v.cityId),
      grade: Number(v.grade),
      educationLevel: v.educationLevel,
      preferredMode: v.preferredMode,
    };

    this.isSaving = true;
    this.serverError = null;

    this.api.update(this.data.student.id, payload).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
        console.error('Save student error:', err);
      },
    });
  }

  onCancel(): void {
    this.dialogRef.close(false);
  }

  error(controlName: string): FormErrorMessage | null {
    return this.formService.getError(this.form, controlName);
  }
}
