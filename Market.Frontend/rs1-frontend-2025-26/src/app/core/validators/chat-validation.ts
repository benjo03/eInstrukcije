import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { CHAT_MAX_LENGTH } from '../constants/chat-constants';

/** Same rule as SendMessageCommandValidator: after trimming, 1 to 2000 characters. */
export function chatContentValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const trimmed = String(control.value ?? '').trim();
    if (trimmed.length === 0) {
      return { required: true };
    }
    if (trimmed.length > CHAT_MAX_LENGTH) {
      return { maxlength: { requiredLength: CHAT_MAX_LENGTH, actualLength: trimmed.length } };
    }
    return null;
  };
}
