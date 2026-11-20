import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { ChatHubService } from '../../../core/services/chat-hub.service';
import { forkJoin } from 'rxjs';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { TutorsApiService } from '../../../api-services/tutors/tutors-api.service';
import { GetMyTutorProfileQueryDto } from '../../../api-services/tutors/tutors-api.model';
import { TutorSubjectsApiService } from '../../../api-services/tutor-subjects/tutor-subjects-api.service';
import { ListMyTutorSubjectsRequest } from '../../../api-services/tutor-subjects/tutor-subjects-api.model';
import { LessonsApiService } from '../../../api-services/lessons/lessons-api.service';
import { LessonListItemDto, LessonStatus, ListMyLessonsRequest } from '../../../api-services/lessons/lessons-api.model';
import { addDays, formatDateOnly, sarajevoNow } from '../../../api-services/lessons/lesson-time';
import { lessonModeKey, lessonStatusKey } from '../../../core/constants/lesson-constants';
import { ReservationsApiService } from '../../../api-services/reservations/reservations-api.service';
import { ListMyReservationsRequest, ReservationStatus } from '../../../api-services/reservations/reservations-api.model';

/** Dashboard of the tutor: profile summary, the number of subjects, today's lessons and the next upcoming lessons. */
@Component({
  selector: 'app-tutor-dashboard',
  standalone: false,
  templateUrl: './tutor-dashboard.component.html',
  styleUrl: './tutor-dashboard.component.scss',
})
export class TutorDashboardComponent extends BaseComponent implements OnInit {
  private tutorsApi = inject(TutorsApiService);
  private subjectsApi = inject(TutorSubjectsApiService);
  private lessonsApi = inject(LessonsApiService);
  private reservationsApi = inject(ReservationsApiService);
  private translate = inject(TranslateService);
  /** Unread messages for the "Messages" card (live from the chat hub). */
  chatHub = inject(ChatHubService);

  readonly lessonModeKey = lessonModeKey;
  readonly lessonStatusKey = lessonStatusKey;
  readonly LessonStatus = LessonStatus;

  profile: GetMyTutorProfileQueryDto | null = null;
  subjectCount = 0;

  /** Today's lessons (Sarajevo date), every status, soonest first. */
  todayLessons: LessonListItemDto[] = [];
  /** The next lessons after today: Scheduled, soonest first, 5 of them. */
  upcomingLessons: LessonListItemDto[] = [];
  lessonsLoading = false;
  lessonsError = false;

  /** Number of Pending reservation requests (totalItems of GET Reservations/me with Status = Pending). */
  pendingCount = 0;
  pendingLoaded = false;

  ngOnInit(): void {
    this.loadLessons();
    this.loadPendingCount();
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
      error: (err) => {
        console.error('Load pending reservations count error:', err);
      },
    });
  }

  private loadLessons(): void {
    // The date of "today" is the Sarajevo date, not the browser's (D17).
    const today = sarajevoNow();

    const todayRequest = new ListMyLessonsRequest();
    todayRequest.from = formatDateOnly(today);
    todayRequest.to = formatDateOnly(today);
    todayRequest.sortBy = 'StartTime';
    todayRequest.sortDir = 'asc';
    todayRequest.paging.pageSize = 50;

    const upcomingRequest = new ListMyLessonsRequest();
    upcomingRequest.from = formatDateOnly(addDays(today, 1));
    upcomingRequest.upcoming = true;
    upcomingRequest.status = LessonStatus.Scheduled;
    upcomingRequest.sortBy = 'StartTime';
    upcomingRequest.sortDir = 'asc';
    upcomingRequest.paging.pageSize = 5;

    this.lessonsLoading = true;
    this.lessonsError = false;

    forkJoin({
      today: this.lessonsApi.listMy(todayRequest),
      upcoming: this.lessonsApi.listMy(upcomingRequest),
    }).subscribe({
      next: ({ today: todayResult, upcoming }) => {
        this.todayLessons = todayResult.items;
        this.upcomingLessons = upcoming.items;
        this.lessonsLoading = false;
      },
      error: (err) => {
        console.error('Load tutor dashboard lessons error:', err);
        this.lessonsError = true;
        this.lessonsLoading = false;
      },
    });
  }
}
