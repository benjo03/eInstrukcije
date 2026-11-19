import { Component, DestroyRef, ElementRef, inject, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import {
  Appearance,
  loadStripe,
  Stripe,
  StripeElementLocale,
  StripeElements,
  StripePaymentElement,
} from '@stripe/stripe-js';
import { catchError, from, of, Subscription, switchMap, takeUntil, takeWhile, timer } from 'rxjs';
import { extractApiErrorMessage } from '../../../core/models/api-error';
import {
  CreatePaymentIntentCommandDto,
  GetPaymentStatusQueryDto,
  ReservationPaymentStatus,
} from '../../../api-services/payments/payments-api.model';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';

export interface PayDialogData {
  reservationId: number;
  subjectName: string;
  tutorName: string;
  /** "dd.MM.yyyy HH:mm - HH:mm", already formatted by the caller. */
  dateText: string;
  /** true when the last payment attempt failed (the button says "Retry"). */
  retry: boolean;
}

/** What the dialog shows. */
export type PayDialogState = 'loading' | 'ready' | 'submitting' | 'confirming' | 'success' | 'failed' | 'timeout' | 'loadError';

/** How often the payment is polled after the card was accepted, and when the dialog gives up waiting. */
const POLL_INTERVAL_MS = 1500;
const POLL_TIMEOUT_MS = 30000;
/** The success state stays visible for a moment before the dialog closes. */
const SUCCESS_CLOSE_DELAY_MS = 2000;

/**
 * Pay dialog (student): Stripe Payment Element for the card payment of an Approved reservation.
 * Flow: GET Payments/config, loadStripe(key), POST Payments/reservations/{id}/intent, mount the Payment Element,
 * stripe.confirmPayment (no redirect). After the card is accepted the dialog polls
 * GET Payments/reservations/{id} until the verified webhook has set Succeeded or Failed.
 * The frontend never sets a payment or reservation status, only the Stripe webhook does.
 * Closes with `true` when the list should be reloaded (paid, or the payment may still be being confirmed).
 */
@Component({
  selector: 'app-pay-dialog',
  standalone: false,
  templateUrl: './pay-dialog.component.html',
  styleUrl: './pay-dialog.component.scss',
})
export class PayDialogComponent implements OnInit, OnDestroy {
  readonly data = inject<PayDialogData>(MAT_DIALOG_DATA);
  private dialogRef = inject(MatDialogRef<PayDialogComponent, boolean>);
  private api = inject(PaymentsApiService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  /** The mount point lives outside any @if, so it exists when the Payment Element is created. */
  @ViewChild('paymentMount', { static: true }) paymentMount!: ElementRef<HTMLElement>;

  state: PayDialogState = 'loading';
  intent: CreatePaymentIntentCommandDto | null = null;
  /** Stripe's own message (declined card, validation) or the backend's message; shown inside the dialog. */
  errorMessage: string | null = null;
  /** The last backend payment failure reason (Failed state after polling). */
  failureReason: string | null = null;

  private stripe: Stripe | null = null;
  private elements: StripeElements | null = null;
  private paymentElement: StripePaymentElement | null = null;
  private polling: Subscription | null = null;
  private closeTimer: Subscription | null = null;
  private reloadOnClose = false;

  ngOnInit(): void {
    this.start();
  }

  ngOnDestroy(): void {
    this.polling?.unsubscribe();
    this.closeTimer?.unsubscribe();
    this.unmount();
  }

  get canSubmit(): boolean {
    return this.state === 'ready' && !!this.stripe && !!this.elements;
  }

  /** Loads the key, creates (or reuses) the intent and mounts the Payment Element. Also used by "Try again". */
  start(): void {
    this.state = 'loading';
    this.errorMessage = null;
    this.failureReason = null;
    this.polling?.unsubscribe();
    this.unmount();

    this.api
      .getConfig()
      .pipe(
        switchMap((config) => (this.stripe ? of(this.stripe) : from(loadStripe(config.publishableKey)))),
        switchMap((stripe) => {
          if (!stripe) {
            throw new Error('Stripe.js did not load');
          }
          this.stripe = stripe;
          return this.api.createIntent(this.data.reservationId);
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        next: (intent) => {
          this.intent = intent;
          this.mountPaymentElement(intent.clientSecret);
          this.state = 'ready';
        },
        error: (err) => {
          console.error('Start payment error:', err);
          this.errorMessage = extractApiErrorMessage(err) ?? this.translate.instant('PAYMENTS.PAY.ERROR_START');
          this.state = 'loadError';
        },
      });
  }

  private mountPaymentElement(clientSecret: string): void {
    if (!this.stripe) return;

    this.elements = this.stripe.elements({
      clientSecret,
      appearance: this.buildAppearance(),
      locale: this.stripeLocale(),
    });
    this.paymentElement = this.elements.create('payment');
    this.paymentElement.mount(this.paymentMount.nativeElement);
  }

  private unmount(): void {
    this.paymentElement?.destroy();
    this.paymentElement = null;
    this.elements = null;
  }

  /**
   * Stripe draws the form in its own iframe, so CSS cannot reach it. The appearance is built at runtime from the
   * computed values of the --app-* tokens, so light and dark theme work and no colour is written here (D27).
   */
  private buildAppearance(): Appearance {
    const style = getComputedStyle(this.paymentMount.nativeElement);
    const token = (name: string): string => style.getPropertyValue(name).trim();

    const surface = token('--app-card-bg');
    const text = token('--app-text');
    const border = token('--app-border');

    return {
      theme: document.documentElement.classList.contains('theme-dark') ? 'night' : 'stripe',
      variables: {
        colorPrimary: token('--app-primary'),
        colorBackground: surface,
        colorText: text,
        colorTextSecondary: token('--app-text-secondary'),
        colorTextPlaceholder: token('--app-text-light'),
        colorDanger: token('--app-error-text'),
        borderRadius: '8px',
      },
      rules: {
        '.Input': { backgroundColor: surface, border: `1px solid ${border}`, color: text },
        '.Tab': { backgroundColor: surface, border: `1px solid ${border}`, color: text },
        '.Label': { color: token('--app-text-secondary') },
      },
    };
  }

  /** Stripe has no Bosnian locale; Croatian is the closest. */
  private stripeLocale(): StripeElementLocale {
    return this.translate.currentLang === 'bs' ? 'hr' : 'en';
  }

  // === Submit ===

  async onSubmit(): Promise<void> {
    if (!this.canSubmit || !this.stripe || !this.elements) return;

    this.state = 'submitting';
    this.errorMessage = null;

    const result = await this.stripe.confirmPayment({
      elements: this.elements,
      redirect: 'if_required',
    });

    if (result.error) {
      // Declined card or validation error: keep the form open, the next try reuses the same intent.
      this.errorMessage = result.error.message ?? this.translate.instant('PAYMENTS.PAY.ERROR_CONFIRM');
      this.state = 'ready';
      return;
    }

    // The card was accepted. Only the verified webhook marks the payment, so wait for it.
    this.reloadOnClose = true;
    this.startPolling(result.paymentIntent?.status);
  }

  // === Waiting for the webhook ===

  private startPolling(stripeStatus: string | undefined): void {
    this.state = 'confirming';
    let last: GetPaymentStatusQueryDto | null = null;

    // When Stripe reports "succeeded" a Failed row can only be left over from an earlier declined attempt
    // (the webhook of this attempt has not arrived yet), so it is not a final answer.
    const isFinal = (s: GetPaymentStatusQueryDto | null): boolean =>
      !!s &&
      (s.paymentStatus === ReservationPaymentStatus.Succeeded ||
        (s.paymentStatus === ReservationPaymentStatus.Failed && stripeStatus !== 'succeeded'));

    this.polling?.unsubscribe();
    this.polling = timer(0, POLL_INTERVAL_MS)
      .pipe(
        // A failed poll (network blip) is not an answer: keep waiting until the timeout.
        switchMap(() => this.api.getForReservation(this.data.reservationId).pipe(catchError(() => of(null)))),
        takeWhile((s) => {
          last = s ?? last;
          return !isFinal(s);
        }, true),
        takeUntil(timer(POLL_TIMEOUT_MS)),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe({
        complete: () => {
          if (last?.paymentStatus === ReservationPaymentStatus.Succeeded) {
            this.onSuccess();
          } else if (isFinal(last)) {
            this.failureReason = last?.failureReason ?? null;
            this.state = 'failed';
          } else {
            // Not an error: the money was accepted, the webhook is only slow.
            this.state = 'timeout';
          }
        },
      });
  }

  private onSuccess(): void {
    this.state = 'success';
    this.closeTimer = timer(SUCCESS_CLOSE_DELAY_MS)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(() => this.close());
  }

  /** Closes the dialog; `true` tells the list to reload. */
  close(): void {
    this.dialogRef.close(this.reloadOnClose);
  }
}
