import {NgModule} from '@angular/core';

import {AdminRoutingModule} from './admin-routing-module';
import {ProductsComponent} from './catalogs/products/products.component';
import {ProductsAddComponent} from './catalogs/products/products-add/products-add.component';
import {ProductsEditComponent} from './catalogs/products/products-edit/products-edit.component';
import {AdminLayoutComponent} from './admin-layout/admin-layout.component';
import {ProductCategoriesComponent} from './catalogs/product-categories/product-categories.component';
import {
  ProductCategoryUpsertComponent
} from './catalogs/product-categories/product-category-upsert/product-category-upsert.component';
import {AdminOrdersComponent} from './orders/admin-orders.component';
import {AdminSettingsComponent} from './admin-settings/admin-settings.component';
import {SharedModule} from '../shared/shared-module';
import { OrderDetailsDialogComponent } from './orders/admin-orders-details-dialog/order-details-dialog.component';
import { ChangeStatusDialogComponent } from './orders/change-status-dialog/change-status-dialog.component';
import { SubjectsComponent } from './subjects/subjects.component';
import { SubjectUpsertComponent } from './subjects/subject-upsert/subject-upsert.component';
import { TutorsComponent } from './tutors/tutors.component';
import { TutorEditComponent } from './tutors/tutor-edit/tutor-edit.component';
import { StudentsComponent } from './students/students.component';
import { StudentEditComponent } from './students/student-edit/student-edit.component';
import { AdminLessonsComponent } from './lessons/lessons.component';
import { AdminReservationPaymentsComponent } from './reservation-payments/reservation-payments.component';
import { ReservationPaymentCreateComponent } from './reservation-payments/reservation-payment-create/reservation-payment-create.component';
import { ReservationPaymentEditComponent } from './reservation-payments/reservation-payment-edit/reservation-payment-edit.component';


@NgModule({
  declarations: [
    ProductsComponent,
    ProductsAddComponent,
    ProductsEditComponent,
    AdminLayoutComponent,
    ProductCategoriesComponent,
    ProductCategoryUpsertComponent,
    AdminOrdersComponent,
    AdminSettingsComponent,
    OrderDetailsDialogComponent,
    ChangeStatusDialogComponent,
    SubjectsComponent,
    SubjectUpsertComponent,
    TutorsComponent,
    TutorEditComponent,
    StudentsComponent,
    StudentEditComponent,
    AdminLessonsComponent,
    AdminReservationPaymentsComponent,
    ReservationPaymentCreateComponent,
    ReservationPaymentEditComponent,
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
  ]
})
export class AdminModule { }
