import { Component, inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { BaseComponent } from '../../../../core/components/base-classes/base-component';
import { duplicateSubjectNames, subjectLevelKey } from '../tutor-search-constants';
import { TutorsApiService } from '../../../../api-services/tutors/tutors-api.service';
import { GetTutorPublicProfileQueryDto } from '../../../../api-services/tutors/tutors-api.model';

export interface TutorProfileDialogData {
  tutorId: number;
}

/** Public tutor card: GET Tutors/{id}/public (no email, phone, username or age). */
@Component({
  selector: 'app-tutor-profile-dialog',
  standalone: false,
  templateUrl: './tutor-profile-dialog.component.html',
  styleUrl: './tutor-profile-dialog.component.scss',
})
export class TutorProfileDialogComponent extends BaseComponent implements OnInit {
  readonly subjectLevelKey = subjectLevelKey;
  /** Names used by more than one subject (different levels): those chips show the level too. */
  duplicateNames = new Set<string>();

  private dialogRef = inject(MatDialogRef<TutorProfileDialogComponent>);
  private data = inject<TutorProfileDialogData>(MAT_DIALOG_DATA);
  private api = inject(TutorsApiService);
  private translate = inject(TranslateService);

  tutor: GetTutorPublicProfileQueryDto | null = null;

  ngOnInit(): void {
    this.startLoading();

    this.api.getPublic(this.data.tutorId).subscribe({
      next: (tutor) => {
        this.tutor = tutor;
        this.duplicateNames = duplicateSubjectNames(tutor.subjects.map((s) => ({ id: s.subjectId, name: s.subjectName })));
        this.stopLoading();
      },
      error: (err) => {
        console.error('Load tutor profile error:', err);
        // 404: the tutor was removed or disabled after the list was loaded.
        const key = err?.status === 404 ? 'TUTOR_SEARCH.PROFILE.NOT_FOUND' : 'TUTOR_SEARCH.PROFILE.ERROR_LOAD';
        this.stopLoading(this.translate.instant(key));
      },
    });
  }

  onClose(): void {
    this.dialogRef.close();
  }
}
