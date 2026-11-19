import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PublicLayoutComponent } from './public-layout/public-layout.component';
import { LandingComponent } from './landing/landing.component';
import { AboutUsComponent } from './about-us/about-us.component';
import { ContactUsComponent } from './contact-us/contact-us.component';
import { TutorRegistrationComponent } from './tutor-registration/tutor-registration.component';
import { StudentRegistrationComponent } from './student-registration/student-registration.component';
import { TutorSearchComponent } from './tutor-search/tutor-search.component';

const routes: Routes = [
  // Registration pages have their own card layout (no public header). They are anonymous (no guard) and
  // must come before the layout route below, whose '**' child redirects everything else to ''.
  { path: 'tutor-registration', component: TutorRegistrationComponent },
  { path: 'student-registration', component: StudentRegistrationComponent },
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      { path: '', component: LandingComponent },
      { path: 'about', component: AboutUsComponent },
      { path: 'contact', component: ContactUsComponent },
      { path: 'tutor-search', component: TutorSearchComponent },
      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule {}
