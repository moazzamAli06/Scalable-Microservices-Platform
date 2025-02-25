/* eslint-disable @angular-eslint/no-output-on-prefix */
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-user-chat',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule],
  templateUrl: './user-chat.component.html',
  styleUrls: ['./user-chat.component.css'],
})
export class UserChatComponent {
  @Input() user?: NetworkItem; // URL of the profile image
  @Input() searchType?: number;
  @Input() isLoading?: boolean;

  constructor(private _messagingService: MessagingService) {}

  openChat(user: any): void {
    this._messagingService.setActiveUser(user);
  }
}
