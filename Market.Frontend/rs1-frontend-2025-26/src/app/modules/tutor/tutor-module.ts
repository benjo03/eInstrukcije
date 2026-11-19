import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { TutorRoutingModule } from './tutor-routing-module';
import { TutorLayoutComponent } from './tutor-layout/tutor-layout.component';
import { TutorDashboardComponent } from './tutor-dashboard/tutor-dashboard.component';
import { TutorProfileComponent } from './tutor-profile/tutor-profile.component';
import { TutorSubjectsComponent } from './tutor-subjects/tutor-subjects.component';
import { TutorScheduleComponent } from './tutor-schedule/tutor-schedule.component';
import { TutorSubjectAddComponent } from './tutor-subjects/tutor-subject-add/tutor-subject-add.component';
import { TutorReservationsComponent } from './tutor-reservations/tutor-reservations.component';
import { TutorEarningsComponent } from './tutor-earnings/tutor-earnings.component';

@NgModule({
  declarations: [
    TutorLayoutComponent,
    TutorDashboardComponent,
    TutorProfileComponent,
    TutorSubjectsComponent,
    TutorSubjectAddComponent,
    TutorScheduleComponent,
    TutorReservationsComponent,
    TutorEarningsComponent,
  ],
  imports: [TutorRoutingModule, SharedModule],
})
export class TutorModule {}
