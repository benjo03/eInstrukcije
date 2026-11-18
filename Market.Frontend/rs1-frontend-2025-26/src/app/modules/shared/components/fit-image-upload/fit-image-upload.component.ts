import { Component, EventEmitter, Input, OnChanges, OnDestroy, Output, SimpleChanges } from '@angular/core';

/** Same list as the backend (ImageSignature). The backend still checks the real file content. */
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];

/**
 * Small reusable image picker: choose, validate (type and size), preview, remove.
 * It does not call the API. The parent receives the File through (fileSelected) and uploads it.
 */
@Component({
  selector: 'app-fit-image-upload',
  standalone: false,
  templateUrl: './fit-image-upload.component.html',
  styleUrl: './fit-image-upload.component.scss',
})
export class FitImageUploadComponent implements OnChanges, OnDestroy {
  /** Relative url of the image that is already saved (shown when no new file is chosen). */
  @Input() currentUrl: string | null | undefined = null;
  /** Maximum file size in bytes, 5 MB like the backend. */
  @Input() maxBytes = 5 * 1024 * 1024;
  @Input() disabled = false;

  /** Emits the chosen File, or null when the choice is removed. */
  @Output() fileSelected = new EventEmitter<File | null>();

  protected previewUrl: string | null = null;
  protected errorKey: 'IMAGE_UPLOAD.INVALID_TYPE' | 'IMAGE_UPLOAD.TOO_LARGE' | null = null;

  get maxMb(): number {
    return Math.floor(this.maxBytes / (1024 * 1024));
  }

  ngOnChanges(changes: SimpleChanges): void {
    // After a successful upload the parent updates currentUrl, so the local preview is no longer needed.
    if (changes['currentUrl'] && !changes['currentUrl'].firstChange) {
      this.revokePreview();
    }
  }

  ngOnDestroy(): void {
    this.revokePreview();
  }

  protected onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    input.value = ''; // the same file can be chosen again
    if (!file) {
      return;
    }

    if (!ALLOWED_TYPES.includes(file.type)) {
      this.reject('IMAGE_UPLOAD.INVALID_TYPE');
      return;
    }
    if (file.size > this.maxBytes) {
      this.reject('IMAGE_UPLOAD.TOO_LARGE');
      return;
    }

    this.errorKey = null;
    this.revokePreview();
    this.previewUrl = URL.createObjectURL(file);
    this.fileSelected.emit(file);
  }

  protected remove(): void {
    this.errorKey = null;
    this.revokePreview();
    this.fileSelected.emit(null);
  }

  private reject(key: 'IMAGE_UPLOAD.INVALID_TYPE' | 'IMAGE_UPLOAD.TOO_LARGE'): void {
    this.errorKey = key;
    this.revokePreview();
    this.fileSelected.emit(null);
  }

  private revokePreview(): void {
    if (this.previewUrl) {
      URL.revokeObjectURL(this.previewUrl);
      this.previewUrl = null;
    }
  }
}
