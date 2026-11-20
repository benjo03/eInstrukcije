import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ChatHubService } from '../../../core/services/chat-hub.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { educationLevelKey, preferredModeKey } from '../../../core/constants/student-constants';
import { lessonModeKey } from '../../../core/constants/lesson-constants';
import { StudentsApiService } from '../../../api-services/students/students-api.service';
import { GetMyStudentProfileQueryDto } from '../../../api-services/students/students-api.model';
import { LessonsApiService } from '../../../api-services/lessons/lessons-api.service';
import { LessonListItemDto, LessonStatus, ListMyLessonsRequest } from '../../../api-services/lessons/lessons-api.model';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ListMyReservationsRequest, ReservationStatus } from '../../../api-services/reservations/reservations-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { BookLessonDialogComponent } from '../../shared/components/book-lesson-dialog/book-lesson-dialog.component';

/** Dashboard of the student: profile summary, the next upcoming lessons and shortcuts. Reservations come with the Reservation step. */
@Component({
  selector: 'app-student-dashboard',
  standalone: false,
  templateUrl: './student-dashboard.component.html',
  styleUrl: './student-dashboard.component.scss',
})
export class StudentDashboardComponent extends BaseComponent implements OnInit {
  private studentsApi = inject(StudentsApiService);
  private lessonsApi = inject(LessonsApiService);
  private reservationsApi = inject(ReservationsApiService);
  private translate = inject(TranslateService);
  /** Unread messages for the "Messages" card (live from the chat hub). */
  chatHub = inject(ChatHubService);
  private dialog = inject(MatDialog);
  private router = inject(Router);
  private dialogHelper = inject(DialogHelperService);

  readonly levelKey = educationLevelKey;
  readonly modeKey = preferredModeKey;
  readonly lessonModeKey = lessonModeKey;

  profile: GetMyStudentProfileQueryDto | null = null;

  /** The next lessons: Scheduled and not ended yet, soonest first, 5 of them. */
  upcomingLessons: LessonListItemDto[] = [];
  upcomingLoading = false;
  upcomingError = false;

  /** Number of Pending reservation requests (totalItems of GET Reservations/me with Status = Pending). */
  pendingCount = 0;
  pendingLoaded = false;

  ngOnInit(): void {
    this.loadUpcoming();
    this.loadPendingCount();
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

  private loadPendingCount(): void {
    // Only the count is needed, so the page is small and totalItems is used.
    const request = new ListMyReservationsRequest();
    request.status = ReservationStatus.Pending;
    request.paging.pageSize = 1;

    this.reservationsApi.listMy(request).subscribe({
      next: (response) => {
        this.pendingCount = response.totalItems;
        this.pendingLoaded = true;
      },
      error: (err) => console.error('Load pending reservations count error:', err),
    });
  }

  private loadUpcoming(): void {
    const request = new ListMyLessonsRequest();
    request.upcoming = true;
    // Upcoming only means "not ended yet": cancelled lessons are left out here.
    request.status = LessonStatus.Scheduled;
    request.sortBy = 'StartTime';
    request.sortDir = 'asc';
    request.paging.pageSize = 5;

    this.upcomingLoading = true;
    this.upcomingError = false;

    this.lessonsApi.listMy(request).subscribe({
      next: (response) => {
        this.upcomingLessons = response.items;
        this.upcomingLoading = false;
      },
      error: (err) => {
        console.error('Load upcoming lessons error:', err);
        this.upcomingError = true;
        this.upcomingLoading = false;
      },
    });
  }

  onBook(): void {
    this.dialog
      .open(BookLessonDialogComponent, { width: '1000px', maxWidth: '95vw', autoFocus: false, data: {} })
      .afterClosed()
      .subscribe((booked: boolean) => {
        if (booked) {
          this.dialogHelper.showBookingRequested().subscribe((toReservations) => {
            if (toReservations) void this.router.navigateByUrl('/student/reservations');
          });
          this.loadUpcoming();
          this.loadPendingCount();
        }
      });
  }
}
