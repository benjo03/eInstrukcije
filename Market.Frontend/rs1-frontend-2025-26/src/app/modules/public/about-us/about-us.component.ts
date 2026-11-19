import { Component } from '@angular/core';

/** About page: what the platform is, how it works in 3 steps, the two roles. Static text in ABOUT.* */
@Component({
  selector: 'app-about-us',
  standalone: false,
  templateUrl: './about-us.component.html',
  styleUrl: './about-us.component.scss',
})
export class AboutUsComponent {
  readonly steps = [
    { icon: 'search', key: 'SEARCH' },
    { icon: 'event_available', key: 'BOOK' },
    { icon: 'credit_card', key: 'PAY' },
  ];

  readonly roles = [
    { icon: 'person', key: 'STUDENT', link: '/student-registration' },
    { icon: 'school', key: 'TUTOR', link: '/tutor-registration' },
  ];
}
