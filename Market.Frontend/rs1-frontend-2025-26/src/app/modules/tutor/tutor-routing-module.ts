import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TutorLayoutComponent } from './tutor-layout/tutor-layout.component';
import { TutorDashboardComponent } from './tutor-dashboard/tutor-dashboard.component';
import { TutorProfileComponent } from './tutor-profile/tutor-profile.component';
import { TutorSubjectsComponent } from './tutor-subjects/tutor-subjects.component';
import { TutorScheduleComponent } from './tutor-schedule/tutor-schedule.component';
import { TutorReservationsComponent } from './tutor-reservations/tutor-reservations.component';
import { TutorEarningsComponent } from './tutor-earnings/tutor-earnings.component';
import { ChatComponent } from '../shared/components/chat/chat.component';

// The parent 'tutor' route in app-routing-module.ts already requires auth + the tutor role (myAuthGuard).
const routes: Routes = [
  {
    path: '',
    component: TutorLayoutComponent,
    children: [
      { path: '', component: TutorDashboardComponent, pathMatch: 'full' },
      { path: 'profile', component: TutorProfileComponent },
      { path: 'subjects', component: TutorSubjectsComponent },
      { path: 'schedule', component: TutorScheduleComponent },
      { path: 'reservations', component: TutorReservationsComponent },
      { path: 'chat', component: ChatComponent },
      { path: 'earnings', component: TutorEarningsComponent },
      { path: '**', redirectTo: '' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class TutorRoutingModule {}
