import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';

/** Limits of the contact form (frontend only: the form has no backend call, like the old one). */
export const CONTACT_LIMITS = {
  nameMax: 100,
  emailMax: 254,
  messageMin: 10,
  messageMax: 2000,
};

/** Same name pattern as the old contact form: letters with single spaces, apostrophes or hyphens. */
const NAME_PATTERN = /^\p{L}+(?:[ '\-]?\p{L}+)*$/u;

/**
 * Contact page: contact details (CONTACT.EMAIL) and a Reactive Form.
 * There is no backend endpoint (the old form had none either), so a valid submit opens the user's mail app
 * with a prefilled mailto: link instead of pretending the message was sent.
 */
@Component({
  selector: 'app-contact-us',
  standalone: false,
  templateUrl: './contact-us.component.html',
  styleUrl: './contact-us.component.scss',
})
export class ContactUsComponent {
  private readonly fb = inject(FormBuilder);
  private readonly translate = inject(TranslateService);

  readonly limits = CONTACT_LIMITS;
  mailOpened = false;

  readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(CONTACT_LIMITS.nameMax), Validators.pattern(NAME_PATTERN)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(CONTACT_LIMITS.emailMax)]],
    message: [
      '',
      [Validators.required, Validators.minLength(CONTACT_LIMITS.messageMin), Validators.maxLength(CONTACT_LIMITS.messageMax)],
    ],
  });

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    const { name, email, message } = this.form.getRawValue();
    const to = this.translate.instant('CONTACT.EMAIL');
    const subject = this.translate.instant('CONTACT.MAIL_SUBJECT', { name });
    const body = `${message}\n\n${name} <${email}>`;
    const href = `mailto:${to}?subject=${encodeURIComponent(subject)}&body=${encodeURIComponent(body)}`;

    this.mailOpened = true;
    window.location.href = href;
  }

  reset(): void {
    this.form.reset();
    this.mailOpened = false;
  }
}
