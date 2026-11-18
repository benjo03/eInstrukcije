import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { StudentRoutingModule } from './student-routing-module';
import { StudentLayoutComponent } from './student-layout/student-layout.component';
import { StudentDashboardComponent } from './student-dashboard/student-dashboard.component';
import { StudentProfileComponent } from './student-profile/student-profile.component';

@NgModule({
  declarations: [StudentLayoutComponent, StudentDashboardComponent, StudentProfileComponent],
  imports: [StudentRoutingModule, SharedModule],
})
export class StudentModule {}
