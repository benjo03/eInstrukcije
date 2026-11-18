import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { GetMyTutorProfileQueryDto } from '../../../api-services/tutors/tutors-api.model';
import { TutorSubjectsApiService } from '../../../api-services/tutor-subjects/tutor-subjects-api.service';
import { ListMyTutorSubjectsRequest } from '../../../api-services/tutor-subjects/tutor-subjects-api.model';

/** Dashboard of the tutor: profile summary and the number of subjects. Lessons and calendar come with the Lesson step. */
@Component({
  selector: 'app-tutor-dashboard',
  standalone: false,
  templateUrl: './tutor-dashboard.component.html',
  styleUrl: './tutor-dashboard.component.scss',
})
export class TutorDashboardComponent extends BaseComponent implements OnInit {
  private tutorsApi = inject(TutorsApiService);
  private subjectsApi = inject(TutorSubjectsApiService);
  private translate = inject(TranslateService);

  profile: GetMyTutorProfileQueryDto | null = null;
  subjectCount = 0;

  ngOnInit(): void {
    this.startLoading();

    forkJoin({
      profile: this.tutorsApi.getMe(),
      // Explicit request: the whole list (the backend default page size is 10).
      subjects: this.subjectsApi.listMy(new ListMyTutorSubjectsRequest()),
    }).subscribe({
      next: ({ profile, subjects }) => {
        this.profile = profile;
        // One subject can have several rows (one per category): count each subject once.
        this.subjectCount = new Set(subjects.items.map((s) => s.subjectId)).size;
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load tutor dashboard error:', err);
        this.stopLoading(this.translate.instant('TUTOR_PANEL.DASHBOARD.ERROR_LOAD'));
      },
    });
  }
}
