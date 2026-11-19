// src/app/modules/shared/services/dialog-helper.service.ts

import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { from, map, Observable, switchMap } from 'rxjs';
import type { PayDialogData } from '../../student/pay-dialog/pay-dialog.component';
import { TranslateService } from '@ngx-translate/core';
import { DialogConfig, DialogType, DialogButton, DialogResult } from '../models/dialog-config.model';
import {FitConfirmDialogComponent} from '../components/fit-confirm-dialog/fit-confirm-dialog.component';

@Injectable({
  providedIn: 'root'
})
export class DialogHelperService {
  constructor(
    private dialog: MatDialog,
    private translate: TranslateService
  ) {}

  /**
   * Opens a custom dialog with full configuration
   */
  open(config: DialogConfig): Observable<DialogResult | undefined> {
    const dialogRef = this.dialog.open(FitConfirmDialogComponent, {
      width: config.width || '450px',
      disableClose: config.disableClose || false,
      data: config,
      panelClass: 'custom-dialog-container'
    });

    return dialogRef.afterClosed();
  }

  /**
   * Shows a simple info dialog with OK button
   */
  showInfo(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.INFO,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.OK, color: 'primary' }
      ]
    });
  }

  /**
   * Shows a success dialog with OK button
   */
  showSuccess(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.SUCCESS,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.OK, color: 'primary' }
      ]
    });
  }

  /**
   * Success dialog after a booking: the lesson is only a request until the tutor approves it.
   * Offers a button to the student's reservations; emits true when the student chose it, false otherwise.
   */
  showBookingRequested(): Observable<boolean> {
    return this.open({
      type: DialogType.SUCCESS,
      titleKey: 'DIALOGS.TITLES.SUCCESS',
      messageKey: 'LESSONS.BOOK.SUCCESS',
      buttons: [
        { type: DialogButton.CLOSE },
        { type: DialogButton.YES, color: 'primary', translationKey: 'LESSONS.BOOK.GO_TO_RESERVATIONS' }
      ]
    }).pipe(map((result) => result?.button === DialogButton.YES));
  }

  /**
   * Opens the student's pay dialog (Stripe Payment Element). Emits true when the reservation list should be
   * reloaded (the card was accepted), false otherwise. The component is loaded on demand so that Stripe.js
   * stays out of the main bundle; it is declared in StudentModule, which is already loaded when this is called.
   */
  openPayDialog(data: PayDialogData): Observable<boolean> {
    return from(import('../../student/pay-dialog/pay-dialog.component')).pipe(
      switchMap(({ PayDialogComponent }) =>
        this.dialog
          .open<unknown, PayDialogData, boolean>(PayDialogComponent, {
            width: '520px',
            maxWidth: '95vw',
            autoFocus: false,
            disableClose: true,
            data,
          })
          .afterClosed()
      ),
      map((reload) => reload === true)
    );
  }

  /**
   * Shows an error dialog with OK button
   */
  showError(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.ERROR,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.OK, color: 'warn' }
      ]
    });
  }

  /**
   * Shows a warning dialog with OK button
   */
  showWarning(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.WARNING,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.OK, color: 'primary' }
      ]
    });
  }

  /**
   * Shows a confirmation dialog with Yes/No buttons
   */
  confirm(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.QUESTION,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.NO },
        { type: DialogButton.YES, color: 'primary' }
      ]
    });
  }

  /**
   * Shows a confirmation dialog with OK/Cancel buttons
   */
  confirmOkCancel(titleKey: string, messageKey: string, params?: any, icon?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.QUESTION,
      titleKey,
      messageKey,
      titleParams: params,
      messageParams: params,
      icon,
      buttons: [
        { type: DialogButton.CANCEL },
        { type: DialogButton.OK, color: 'primary' }
      ]
    });
  }

  /**
   * Shows a delete confirmation dialog
   */
  confirmDelete(itemName: string, messageKey?: string): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.WARNING,
      titleKey: 'DIALOGS.TITLES.CONFIRM_DELETE',
      messageKey: messageKey || 'DIALOGS.MESSAGES.DELETE_CONFIRM',
      messageParams: { name: itemName },
      icon: 'delete_forever',
      buttons: [
        { type: DialogButton.CANCEL },
        { type: DialogButton.DELETE, color: 'warn' }
      ]
    });
  }

  /**
   * Shows unsaved changes confirmation
   */
  confirmUnsavedChanges(): Observable<DialogResult | undefined> {
    return this.open({
      type: DialogType.WARNING,
      titleKey: 'DIALOGS.TITLES.UNSAVED_CHANGES',
      messageKey: 'DIALOGS.MESSAGES.UNSAVED_CHANGES',
      icon: 'warning',
      buttons: [
        { type: DialogButton.NO },
        { type: DialogButton.YES, color: 'primary' }
      ]
    });
  }

  /**
   * Shows a custom dialog with custom buttons
   */
  showCustom(config: DialogConfig): Observable<DialogResult | undefined> {
    return this.open(config);
  }

  // Convenience methods for common scenarios

  /**
   * Product Category specific dialogs
   */
  productCategory = {
    confirmDelete: (categoryName: string) => {
      return this.confirmDelete(
        categoryName,
        'PRODUCT_CATEGORIES.DIALOGS.DELETE_MESSAGE'
      );
    },

    showCreateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCT_CATEGORIES.DIALOGS.SUCCESS_CREATE'
      );
    },

    showUpdateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCT_CATEGORIES.DIALOGS.SUCCESS_UPDATE'
      );
    },

    showDeleteSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCT_CATEGORIES.DIALOGS.SUCCESS_DELETE'
      );
    },

    showCreateError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCT_CATEGORIES.DIALOGS.ERROR_CREATE'
      );
    },

    showUpdateError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCT_CATEGORIES.DIALOGS.ERROR_UPDATE'
      );
    },

    showDeleteError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCT_CATEGORIES.DIALOGS.ERROR_DELETE'
      );
    }
  };

  /**
   * Subject specific dialogs
   */
  subject = {
    confirmDelete: (subjectName: string) => {
      return this.confirmDelete(
        subjectName,
        'SUBJECTS.DIALOGS.DELETE_MESSAGE'
      );
    },

    showCreateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'SUBJECTS.DIALOGS.SUCCESS_CREATE'
      );
    },

    showUpdateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'SUBJECTS.DIALOGS.SUCCESS_UPDATE'
      );
    },

    showDeleteSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'SUBJECTS.DIALOGS.SUCCESS_DELETE'
      );
    }
  };

  /**
   * Tutor specific dialogs
   */
  tutor = {
    confirmDelete: (tutorName: string) => {
      return this.confirmDelete(
        tutorName,
        'TUTORS.DIALOGS.DELETE_MESSAGE'
      );
    },

    showUpdateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'TUTORS.DIALOGS.SUCCESS_UPDATE'
      );
    },

    showDeleteSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'TUTORS.DIALOGS.SUCCESS_DELETE'
      );
    }
  };

  /**
   * Student specific dialogs
   */
  student = {
    confirmDelete: (studentName: string) => {
      return this.confirmDelete(
        studentName,
        'STUDENTS.DIALOGS.DELETE_MESSAGE'
      );
    },

    showUpdateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'STUDENTS.DIALOGS.SUCCESS_UPDATE'
      );
    },

    showDeleteSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'STUDENTS.DIALOGS.SUCCESS_DELETE'
      );
    }
  };

  /**
   * "My subjects" (tutor panel) dialogs
   */
  tutorSubject = {
    confirmRemove: (subjectName: string) => {
      return this.confirmDelete(
        subjectName,
        'TUTOR_PANEL.SUBJECTS.DIALOGS.REMOVE_MESSAGE'
      );
    },

    showAddSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'TUTOR_PANEL.SUBJECTS.DIALOGS.SUCCESS_ADD'
      );
    },

    showRemoveSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'TUTOR_PANEL.SUBJECTS.DIALOGS.SUCCESS_REMOVE'
      );
    }
  };

  /**
   * Product specific dialogs
   */
  product = {
    confirmDelete: (productName: string) => {
      return this.confirmDelete(
        productName,
        'PRODUCTS.DIALOGS.DELETE_MESSAGE'
      );
    },

    confirmCancel: () => {
      return this.confirm(
        'PRODUCTS.DIALOGS.UNSAVED_CHANGES',
        'PRODUCTS.DIALOGS.CONFIRM_CANCEL'
      );
    },

    showCreateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCTS.DIALOGS.SUCCESS_CREATE'
      );
    },

    showUpdateSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCTS.DIALOGS.SUCCESS_UPDATE'
      );
    },

    showDeleteSuccess: () => {
      return this.showSuccess(
        'DIALOGS.TITLES.SUCCESS',
        'PRODUCTS.DIALOGS.SUCCESS_DELETE'
      );
    },

    showCreateError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCTS.DIALOGS.ERROR_CREATE'
      );
    },

    showUpdateError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCTS.DIALOGS.ERROR_UPDATE'
      );
    },

    showDeleteError: () => {
      return this.showError(
        'DIALOGS.TITLES.ERROR',
        'PRODUCTS.DIALOGS.ERROR_DELETE'
      );
    }
  };
}
