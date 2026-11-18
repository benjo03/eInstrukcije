import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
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
import {
  GetMyStudentProfileQueryDto,
  UpdateMyStudentProfileCommand,
} from '../../../api-services/students/students-api.model';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { StudentAccountService } from '../services/student-account.service';
import { StudentProfileFormService } from './services/student-profile-form.service';

/** Own profile of the student: GET/PUT Students/me and the profile photo (POST Users/me/profile-image). */
@Component({
  selector: 'app-student-profile',
  standalone: false,
  templateUrl: './student-profile.component.html',
  styleUrl: './student-profile.component.scss',
  providers: [StudentProfileFormService],
})
export class StudentProfileComponent extends BaseFormComponent<GetMyStudentProfileQueryDto> implements OnInit {
  private formService = inject(StudentProfileFormService);
  private studentsApi = inject(StudentsApiService);
  private usersApi = inject(UsersApiService);
  private citiesApi = inject(CitiesApiService);
  private account = inject(StudentAccountService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  /** Name, email, gender, phone and username limits are the same for every user (UserFieldRules). */
  readonly limits = TUTOR_LIMITS;
  readonly studentLimits = STUDENT_LIMITS;
  readonly levelOptions = EDUCATION_LEVEL_OPTIONS;
  readonly modeOptions = PREFERRED_MODE_OPTIONS;

  genders: TutorGenderOption[] = [...TUTOR_GENDERS];
  cities: ListCitiesQueryDto[] = [];
  /** Message from the backend (400 validation, 404, 409 duplicate username or email) shown above the button. */
  serverError: string | null = null;
  isSaving = false;

  // --- photo ---
  /** Relative url of the saved photo. */
  profileImageUrl: string | null = null;
  selectedImage: File | null = null;
  isUploadingImage = false;
  imageError: string | null = null;

  ngOnInit(): void {
    this.loadData();
  }

  /** Upper end of the grade range for the level that is selected now (hint text). */
  get maxGrade(): number {
    return maxGradeFor(this.form?.get('educationLevel')?.value);
  }

  protected loadData(): void {
    this.startLoading();

    forkJoin({
      profile: this.studentsApi.getMe(),
      // Explicit request: the backend default page size is 10 and there are more cities.
      cities: this.citiesApi.list(new ListCitiesRequest()),
    }).subscribe({
      next: ({ profile, cities }) => {
        this.model = profile;
        this.cities = cities.items;
        this.profileImageUrl = profile.profileImageUrl ?? null;
        this.form = this.formService.createForm(profile);

        // A stored gender that is not one of the two options is kept as an extra option, so the select is never empty.
        if (profile.gender && !this.genders.some((g) => g.value === profile.gender)) {
          this.genders.push({ value: profile.gender, labelKey: profile.gender });
        }

        this.stopLoading();
      },
      error: (err) => {
        console.error('Load student profile error:', err);
        this.stopLoading(extractApiErrorMessage(err) ?? this.translate.instant('STUDENT_PANEL.PROFILE.ERROR_LOAD'));
      },
    });
  }

  protected save(): void {
    const v = this.form.value;
    const payload: UpdateMyStudentProfileCommand = {
      firstName: v.firstName.trim(),
      lastName: v.lastName.trim(),
      username: v.username.trim(),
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

    this.studentsApi.updateMe(payload).subscribe({
      next: () => {
        this.isSaving = false;
        // The saved username is the new "own" username for the availability check.
        this.formService.ownUsername = payload.username;
        this.form.markAsPristine();
        this.account.setName(payload.firstName, payload.lastName);
        this.toaster.success(this.translate.instant('STUDENT_PANEL.PROFILE.SAVED'));
      },
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? this.translate.instant('ERRORS.GENERIC');
        console.error('Save student profile error:', err);
      },
    });
  }

  // === Photo ===

  onImageSelected(file: File | null): void {
    this.selectedImage = file;
    this.imageError = null;
  }

  uploadImage(): void {
    if (!this.selectedImage || this.isUploadingImage) return;

    this.isUploadingImage = true;
    this.imageError = null;

    this.usersApi.uploadMyProfileImage(this.selectedImage).subscribe({
      next: (result) => {
        this.isUploadingImage = false;
        this.selectedImage = null;
        this.profileImageUrl = result.profileImageUrl;
        // The header avatar shows the new photo too.
        this.account.setProfileImageUrl(result.profileImageUrl);
        this.toaster.success(this.translate.instant('IMAGE_UPLOAD.UPLOADED'));
      },
      error: (err) => {
        this.isUploadingImage = false;
        this.imageError = extractApiErrorMessage(err) ?? this.translate.instant('IMAGE_UPLOAD.UPLOAD_FAILED');
        console.error('Upload profile image error:', err);
      },
    });
  }

  error(controlName: string): FormErrorMessage | null {
    return this.formService.getError(this.form, controlName);
  }
}
