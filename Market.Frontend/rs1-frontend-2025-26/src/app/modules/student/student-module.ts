import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { StudentRoutingModule } from './student-routing-module';
import { StudentLayoutComponent } from './student-layout/student-layout.component';
import { StudentDashboardComponent } from './student-dashboard/student-dashboard.component';
import { StudentProfileComponent } from './student-profile/student-profile.component';
import { StudentLessonsComponent } from './student-lessons/student-lessons.component';
import { StudentReservationsComponent } from './student-reservations/student-reservations.component';
import { PayDialogComponent } from './pay-dialog/pay-dialog.component';
import { StudentPaymentsComponent } from './student-payments/student-payments.component';

@NgModule({
  declarations: [StudentLayoutComponent, StudentDashboardComponent, StudentProfileComponent, StudentLessonsComponent, StudentReservationsComponent, PayDialogComponent, StudentPaymentsComponent],
  imports: [StudentRoutingModule, SharedModule],
})
export class StudentModule {}
