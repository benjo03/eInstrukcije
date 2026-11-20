import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { StudentLayoutComponent } from './student-layout/student-layout.component';
import { StudentDashboardComponent } from './student-dashboard/student-dashboard.component';
import { StudentProfileComponent } from './student-profile/student-profile.component';
import { StudentLessonsComponent } from './student-lessons/student-lessons.component';
import { StudentReservationsComponent } from './student-reservations/student-reservations.component';
import { StudentPaymentsComponent } from './student-payments/student-payments.component';
import { ChatComponent } from '../shared/components/chat/chat.component';

// The parent 'student' route in app-routing-module.ts already requires auth + the student role (myAuthGuard).
const routes: Routes = [
  {
    path: '',
    component: StudentLayoutComponent,
    children: [
      { path: '', component: StudentDashboardComponent, pathMatch: 'full' },
      { path: 'lessons', component: StudentLessonsComponent },
      { path: 'reservations', component: StudentReservationsComponent },
      { path: 'payments', component: StudentPaymentsComponent },
      { path: 'chat', component: ChatComponent },
      { path: 'profile', component: StudentProfileComponent },
      { path: '**', redirectTo: '' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class StudentRoutingModule {}
