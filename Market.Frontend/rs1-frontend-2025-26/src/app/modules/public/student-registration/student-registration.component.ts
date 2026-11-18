import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { BaseFormComponent } from '../../../core/components/base-classes/base-form-component';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  FormErrorMessage,
  TUTOR_GENDERS,
  TUTOR_LIMITS,
  TutorGenderOption,
} from '../../../core/validators/tutor-validation';
import { maxGradeFor, STUDENT_LIMITS } from '../../../core/validators/student-validation';
import { EDUCATION_LEVEL_OPTIONS, PREFERRED_MODE_OPTIONS } from '../../../core/constants/student-constants';
import { ToasterService } from '../../../core/services/toaster.service';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import { RegisterStudentCommand } from '../../../api-services/students/students-api.model';
import { StudentRegistrationFormService } from './services/student-registration-form.service';

/** Public student registration: a Material stepper with 3 steps, no photo (D26), no token afterwards (D3). */
@Component({
  selector: 'app-student-registration',
  standalone: false,
  templateUrl: './student-registration.component.html',
  styleUrl: './student-registration.component.scss',
  providers: [StudentRegistrationFormService],
})
export class StudentRegistrationComponent extends BaseFormComponent<RegisterStudentCommand> implements OnInit {
  private formService = inject(StudentRegistrationFormService);
  private citiesApi = inject(CitiesApiService);
  private studentsApi = inject(StudentsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  /** Name, email, gender, phone, username and password limits are the same for every user (UserFieldRules). */
  readonly limits = TUTOR_LIMITS;
  readonly studentLimits = STUDENT_LIMITS;
  readonly genders: readonly TutorGenderOption[] = TUTOR_GENDERS;
  readonly levelOptions = EDUCATION_LEVEL_OPTIONS;
  readonly modeOptions = PREFERRED_MODE_OPTIONS;

  cities: ListCitiesQueryDto[] = [];
  showPassword = false;
  showConfirmPassword = false;
  /** Message from the backend (409 duplicate username or email, 400, 404) shown above the buttons. */
  serverError: string | null = null;

  ngOnInit(): void {
    this.form = this.formService.createForm();
    this.loadCities();
    this.initForm(false);
  }

  /** Upper end of the grade range for the level that is selected now (hint text). */
  get maxGrade(): number {
    return maxGradeFor(this.form.get('school.educationLevel')?.value);
  }

  private loadCities(): void {
    // Explicit request: the backend default page size is 10 and there are more cities.
    this.citiesApi.list(new ListCitiesRequest()).subscribe({
      next: (response) => (this.cities = response.items),
      error: (err) => console.error('Load cities error:', err),
    });
  }

  /** Not used: there is no edit mode. */
  protected loadData(): void {}

  protected save(): void {
    const p = this.form.value.personal;
    const s = this.form.value.school;
    const a = this.form.value.account;

    // No role, no id, no photo: the backend decides all of that (professor item 5, D26).
    const payload: RegisterStudentCommand = {
      firstName: p.firstName.trim(),
      lastName: p.lastName.trim(),
      username: a.username.trim(),
      email: p.email.trim(),
      password: a.password,
      gender: p.gender,
      age: Number(p.age),
      phoneNumber: p.phoneNumber.trim(),
      cityId: Number(p.cityId),
      grade: Number(s.grade),
      educationLevel: s.educationLevel,
      preferredMode: s.preferredMode,
    };

    this.startLoading();
    this.serverError = null;

    this.studentsApi.register(payload).subscribe({
      next: () => {
        this.stopLoading();
        // D3: registration returns no token, so the next step is the login page.
        this.toaster.success(this.translate.instant('STUDENT_REGISTRATION.SUCCESS'), 6000);
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        console.error('Student registration error:', err);
        this.stopLoading();
        this.serverError = extractApiErrorMessage(err) ?? this.translate.instant('ERRORS.GENERIC');
      },
    });
  }

  /** The submit button also covers a pending username check. */
  override onSubmit(): void {
    if (this.form.pending) return;
    super.onSubmit();
  }

  /** Next button: show the errors of the step first; the linear stepper does not move on while the step is invalid. */
  markStep(group: 'personal' | 'school' | 'account'): void {
    this.form.get(group)?.markAllAsTouched();
  }

  error(path: string): FormErrorMessage | null {
    return this.formService.getError(this.form, path);
  }
}
