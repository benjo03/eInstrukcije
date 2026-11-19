import {NgModule} from '@angular/core';

import {PublicRoutingModule} from './public-routing-module';
import {PublicLayoutComponent} from './public-layout/public-layout.component';
import {SearchProductsComponent} from './search-products/search-products.component';
import {TutorRegistrationComponent} from './tutor-registration/tutor-registration.component';
import {StudentRegistrationComponent} from './student-registration/student-registration.component';
import {LandingComponent} from './landing/landing.component';
import {AboutUsComponent} from './about-us/about-us.component';
import {ContactUsComponent} from './contact-us/contact-us.component';
import {TutorSearchComponent} from './tutor-search/tutor-search.component';
import {TutorProfileDialogComponent} from './tutor-search/tutor-profile-dialog/tutor-profile-dialog.component';
import {SharedModule} from '../shared/shared-module';


@NgModule({
  declarations: [
    PublicLayoutComponent,
    LandingComponent,
    AboutUsComponent,
    ContactUsComponent,
    SearchProductsComponent,
    TutorRegistrationComponent,
    StudentRegistrationComponent,
    TutorSearchComponent,
    TutorProfileDialogComponent
  ],
  imports: [
    SharedModule,
    PublicRoutingModule,
  ]
})
export class PublicModule { }
