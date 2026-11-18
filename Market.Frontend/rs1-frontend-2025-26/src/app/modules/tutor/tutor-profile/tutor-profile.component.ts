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
import { ToasterService } from '../../../core/services/toaster.service';
import { CitiesApiService } from '../../../api-services/cities/cities-api.service';
import { ListCitiesQueryDto, ListCitiesRequest } from '../../../api-services/cities/cities-api.model';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import {
  GetMyTutorProfileQueryDto,
  UpdateMyTutorProfileCommand,
} from '../../../api-services/tutors/tutors-api.model';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { TutorAccountService } from '../services/tutor-account.service';
import { TutorProfileFormService } from './services/tutor-profile-form.service';

/** Own profile of the tutor: GET/PUT Tutors/me and the profile photo (POST Users/me/profile-image). */
@Component({
  selector: 'app-tutor-profile',
  standalone: false,
  templateUrl: './tutor-profile.component.html',
  styleUrl: './tutor-profile.component.scss',
  providers: [TutorProfileFormService],
})
export class TutorProfileComponent extends BaseFormComponent<GetMyTutorProfileQueryDto> implements OnInit {
  private formService = inject(TutorProfileFormService);
  private tutorsApi = inject(TutorsApiService);
  private usersApi = inject(UsersApiService);
  private citiesApi = inject(CitiesApiService);
  private account = inject(TutorAccountService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  readonly limits = TUTOR_LIMITS;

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

  protected loadData(): void {
    this.startLoading();

    forkJoin({
      profile: this.tutorsApi.getMe(),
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
        console.error('Load tutor profile error:', err);
        this.stopLoading(extractApiErrorMessage(err) ?? this.translate.instant('TUTOR_PANEL.PROFILE.ERROR_LOAD'));
      },
    });
  }

  protected save(): void {
    const v = this.form.value;
    const payload: UpdateMyTutorProfileCommand = {
      firstName: v.firstName.trim(),
      lastName: v.lastName.trim(),
      username: v.username.trim(),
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

    this.tutorsApi.updateMe(payload).subscribe({
      next: () => {
        this.isSaving = false;
        // The saved username is the new "own" username for the availability check.
        this.formService.ownUsername = payload.username;
        this.form.markAsPristine();
        this.account.setName(payload.firstName, payload.lastName);
        this.toaster.success(this.translate.instant('TUTOR_PANEL.PROFILE.SAVED'));
      },
      error: (err) => {
        this.isSaving = false;
        this.serverError = extractApiErrorMessage(err) ?? this.translate.instant('ERRORS.GENERIC');
        console.error('Save tutor profile error:', err);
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
