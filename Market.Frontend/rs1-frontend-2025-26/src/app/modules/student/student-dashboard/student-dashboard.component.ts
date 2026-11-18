import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { educationLevelKey, preferredModeKey } from '../../../core/constants/student-constants';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import { GetMyStudentProfileQueryDto } from '../../../api-services/students/students-api.model';

/** Dashboard of the student: profile summary and shortcuts. Lessons and reservations come with the Lesson and Reservation steps. */
@Component({
  selector: 'app-student-dashboard',
  standalone: false,
  templateUrl: './student-dashboard.component.html',
  styleUrl: './student-dashboard.component.scss',
})
export class StudentDashboardComponent extends BaseComponent implements OnInit {
  private studentsApi = inject(StudentsApiService);
  private translate = inject(TranslateService);

  readonly levelKey = educationLevelKey;
  readonly modeKey = preferredModeKey;

  profile: GetMyStudentProfileQueryDto | null = null;

  ngOnInit(): void {
    this.startLoading();

    this.studentsApi.getMe().subscribe({
      next: (profile) => {
        this.profile = profile;
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load student dashboard error:', err);
        this.stopLoading(this.translate.instant('STUDENT_PANEL.DASHBOARD.ERROR_LOAD'));
      },
    });
  }
}
