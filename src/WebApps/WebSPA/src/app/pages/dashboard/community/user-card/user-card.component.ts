import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-user-card',
  standalone: true,
  templateUrl: './user-card.component.html',
  styleUrls: ['./user-card.component.css'],
})
export class UserCardComponent {
  @Input() profileImage: string = ''; // URL of the profile image
  @Input() userName: string = ''; // Name of the user
  @Input() jobTitle: string = ''; // Job title of the user
  @Input() companyName: string = ''; // Name of the company
}
