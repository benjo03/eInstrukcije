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
import { ToasterService } from '../../../core/services/toaster.service';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { RegisterTutorCommand } from '../../../api-services/tutors/tutors-api.model';
import { TutorRegistrationFormService } from './services/tutor-registration-form.service';

/** Public tutor registration: a Material stepper with 3 steps, no photo (D26), no token afterwards (D3). */
@Component({
  selector: 'app-tutor-registration',
  standalone: false,
  templateUrl: './tutor-registration.component.html',
  styleUrl: './tutor-registration.component.scss',
  providers: [TutorRegistrationFormService],
})
export class TutorRegistrationComponent extends BaseFormComponent<RegisterTutorCommand> implements OnInit {
  private formService = inject(TutorRegistrationFormService);
  private citiesApi = inject(CitiesApiService);
  private tutorsApi = inject(TutorsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  readonly limits = TUTOR_LIMITS;
  readonly genders: readonly TutorGenderOption[] = TUTOR_GENDERS;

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
    const w = this.form.value.professional;
    const a = this.form.value.account;

    // No role, no id, no photo: the backend decides all of that (professor item 5, D26).
    const payload: RegisterTutorCommand = {
      firstName: p.firstName.trim(),
      lastName: p.lastName.trim(),
      username: a.username.trim(),
      email: p.email.trim(),
      password: a.password,
      gender: p.gender,
      age: Number(p.age),
      phoneNumber: p.phoneNumber.trim(),
      cityId: Number(p.cityId),
      qualifications: w.qualifications.trim(),
      yearsOfExperience: Number(w.yearsOfExperience),
      availability: w.availability.trim(),
      policy: w.policy.trim(),
      hourlyRate: Number(w.hourlyRate),
      isLiveAvailable: !!w.isLiveAvailable,
    };

    this.startLoading();
    this.serverError = null;

    this.tutorsApi.register(payload).subscribe({
      next: () => {
        this.stopLoading();
        // D3: registration returns no token, so the next step is the login page.
        this.toaster.success(this.translate.instant('TUTOR_REGISTRATION.SUCCESS'), 6000);
        this.router.navigate(['/auth/login']);
      },
      error: (err) => {
        console.error('Tutor registration error:', err);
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
  markStep(group: 'personal' | 'professional' | 'account'): void {
    this.form.get(group)?.markAllAsTouched();
  }

  error(path: string): FormErrorMessage | null {
    return this.formService.getError(this.form, path);
  }

  /** Characters used in a textarea, for the "n/max" hint. */
  length(path: string): number {
    return (this.form.get(path)?.value as string | null)?.length ?? 0;
  }
}
