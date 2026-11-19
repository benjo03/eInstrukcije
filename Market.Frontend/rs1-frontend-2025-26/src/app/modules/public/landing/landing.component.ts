import { Component } from '@angular/core';

/** Public home page: hero, three features, call to action. Static content, texts in LANDING.* */
@Component({
  selector: 'app-landing',
  standalone: false,
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss',
})
export class LandingComponent {
  readonly features = [
    { icon: 'search', key: 'FIND' },
    { icon: 'event_available', key: 'BOOK' },
    { icon: 'credit_card', key: 'PAY' },
  ];
}
