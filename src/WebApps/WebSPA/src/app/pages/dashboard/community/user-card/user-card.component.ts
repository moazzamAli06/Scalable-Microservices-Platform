import { Component, Input } from '@angular/core';
import { ConnectedUser, NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { ButtonComponent } from '@lib/components/shared/button/button.component';

@Component({
  selector: 'app-user-card',
  standalone: true,
  imports: [CommonModule, ButtonComponent],
  templateUrl: './user-card.component.html',
  styleUrls: ['./user-card.component.css'],
})
export class UserCardComponent {
  @Input() user?: NetworkItem; // URL of the profile image
  @Input() searchType?: number;
  constructor(private _messagingService: MessagingService) {}
  openChat(user: ConnectedUser): void {
    this._messagingService.setActiveUser(user);
  }
}
