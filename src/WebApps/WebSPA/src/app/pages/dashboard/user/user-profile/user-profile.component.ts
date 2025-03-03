import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [],
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css',
})
export class UserProfileComponent {
  @Input() name!: string | null;
  @Input() designation!: string | null;
  @Input() description!: string | null;
  @Input() imageUrl!: string | null;
  @Input() buttonLabel: string = 'Connect';
}
