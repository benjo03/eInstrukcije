import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import { SubjectsComponent } from './subjects/subjects.component';
import { TutorsComponent } from './tutors/tutors.component';
import { StudentsComponent } from './students/students.component';
import { AdminLessonsComponent } from './lessons/lessons.component';
import { AdminReservationPaymentsComponent } from './reservation-payments/reservation-payments.component';
import { myAuthGuard, myAuthData } from '../../core/guards/my-auth-guard';

const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      // SUBJECTS (the parent 'admin' route already requires admin; repeated here to be explicit)
      {
        path: 'subjects',
        component: SubjectsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, requireAdmin: true }),
      },

      // TUTORS
      {
        path: 'tutors',
        component: TutorsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, requireAdmin: true }),
      },

      // STUDENTS
      {
        path: 'students',
        component: StudentsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, requireAdmin: true }),
      },

      // LESSONS
      {
        path: 'lessons',
        component: AdminLessonsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, requireAdmin: true }),
      },

      // RESERVATION PAYMENTS
      {
        path: 'reservation-payments',
        component: AdminReservationPaymentsComponent,
        canActivate: [myAuthGuard],
        data: myAuthData({ requireAuth: true, requireAdmin: true }),
      },

      {
        path: 'settings',
        component: AdminSettingsComponent,
      },


      // default admin route → /admin/subjects
      {
        path: '',
        redirectTo: 'subjects',
        pathMatch: 'full',
      },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class AdminRoutingModule {}
