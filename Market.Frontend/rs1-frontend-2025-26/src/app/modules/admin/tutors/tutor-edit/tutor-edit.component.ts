import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TutorsApiService } from '../../../../api-services/tutors/tutors-api.service';
import { ListTutorsQueryDto, UpdateTutorCommand } from '../../../../api-services/tutors/tutors-api.model';
import { CitiesApiService } from '../../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../../api-services/cities/cities-api.model';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../subjects/services/subject-form.service';
import { FormErrorMessage, TUTOR_GENDERS, TUTOR_LIMITS, TutorGenderOption } from '../../../../core/validators/tutor-validation';
import { TutorFormService } from '../services/tutor-form.service';

export interface TutorEditDialogData {
  tutor: ListTutorsQueryDto;
}

@Component({
  selector: 'app-tutor-edit',
  standalone: false,
  templateUrl: './tutor-edit.component.html',
  styleUrl: './tutor-edit.component.scss',
  providers: [TutorFormService],
})
export class TutorEditComponent extends BaseFormComponent<ListTutorsQueryDto> implements OnInit {
  private dialogRef = inject(MatDialogRef<TutorEditComponent>);
  private data = inject<TutorEditDialogData>(MAT_DIALOG_DATA);
  private api = inject(TutorsApiService);
  private citiesApi = inject(CitiesApiService);
  private formService = inject(TutorFormService);

  readonly limits = TUTOR_LIMITS;

  genders: TutorGenderOption[] = [...TUTOR_GENDERS];
  cities: ListCitiesQueryDto[] = [];
  /** Message from the backend (400 validation, 404, 409 duplicate email) shown above the buttons. */
  serverError: string | null = null;
  isSaving = false;

  ngOnInit(): void {
    this.model = this.data.tutor;
    this.form = this.formService.createTutorForm(this.data.tutor);

    // A tutor whose stored gender is not one of the two options keeps it as an extra option, so the select is never empty.
    const gender = this.data.tutor.gender;
    if (gender && !this.genders.some((g) => g.value === gender)) {
      this.genders.push({ value: gender, labelKey: gender });
    }

    this.loadCities();
    this.initForm(true);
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
    const payload: UpdateTutorCommand = {
      firstName: v.firstName.trim(),
      lastName: v.lastName.trim(),
      email: v.email.trim(),
      gender: v.gender,
      age: Number(v.age),
      phoneNumber: v.phoneNumber.trim(),
      cityId: Number(v.cityId),
      qualifications: v.qualifications.trim(),
      yearsOfExperience: Number(v.yearsOfExperience),
      availability: v.availability.trim(),
      policy: v.policy.trim(),
      hourlyRate: Number(v.hourlyRate),
      isLiveAvailable: !!v.isLiveAvailable,
    };

    this.isSaving = true;
    this.serverError = null;

    this.api.update(this.data.tutor.id, payload).subscribe({
      next: () => this.dialogRef.close(true),
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? 'ERRORS.GENERIC';
        console.error('Save tutor error:', err);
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
