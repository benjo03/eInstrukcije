import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ProductsComponent } from './catalogs/products/products.component';
import { ProductsAddComponent } from './catalogs/products/products-add/products-add.component';
import { ProductsEditComponent } from './catalogs/products/products-edit/products-edit.component';
import { ProductCategoriesComponent } from './catalogs/product-categories/product-categories.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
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
      // PRODUCTS
      {
        path: 'products',
        component: ProductsComponent,
      },
      {
        path: 'products/add',
        component: ProductsAddComponent,
      },
      {
        path: 'products/:id/edit',
        component: ProductsEditComponent,
      },

      // PRODUCT CATEGORIES
      {
        path: 'product-categories',
        component: ProductCategoriesComponent,
      },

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
        path: 'orders',
        component: AdminOrdersComponent,
      },

      {
        path: 'settings',
        component: AdminSettingsComponent,
      },


      // default admin route → /admin/products
      {
        path: '',
        redirectTo: 'products',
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
