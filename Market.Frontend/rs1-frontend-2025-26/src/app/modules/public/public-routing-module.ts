import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { PublicLayoutComponent } from './public-layout/public-layout.component';
import { SearchProductsComponent } from './search-products/search-products.component';
import { TutorRegistrationComponent } from './tutor-registration/tutor-registration.component';
import { StudentRegistrationComponent } from './student-registration/student-registration.component';
import { TutorSearchComponent } from './tutor-search/tutor-search.component';

const routes: Routes = [
  // Public tutor pages. They are anonymous (no guard) and must come before the layout route below,
  // whose '**' child redirects everything else to ''.
  { path: 'tutor-registration', component: TutorRegistrationComponent },
  { path: 'tutor-search', component: TutorSearchComponent },
  // Public student registration (decision 6b): anonymous too.
  { path: 'student-registration', component: StudentRegistrationComponent },
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      {
        path: '',
        component: SearchProductsComponent
      },
      // kasnije može i ovako:
      // { path: 'about', component: AboutComponent },
      // { path: 'contact', component: ContactComponent },

      { path: '**', redirectTo: '' }
    ]
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PublicRoutingModule {}
