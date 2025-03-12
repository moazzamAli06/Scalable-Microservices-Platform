/* eslint-disable @angular-eslint/no-output-on-prefix */
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ConnectedUser, NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { storage } from '@lib/utils';
import { SubscriptionType } from '@lib/enums/network.enum';

@Component({
  selector: 'app-user-chat',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule],
  templateUrl: './user-chat.component.html',
  styleUrls: ['./user-chat.component.css'],
})
export class UserChatComponent {
  @Input() user?: NetworkItem | ConnectedUser; // URL of the profile image
  @Input() searchType?: number;
  @Input() isLoading?: boolean;
  userId = storage.getUserId();
  subscriptionType = SubscriptionType;
  activeUser: ConnectedUser | null = null;

  constructor(private _messagingService: MessagingService) {}

  ngOnInit(): void {
    this._messagingService.getActiveUser().subscribe(user => {
      this.activeUser = user as ConnectedUser;
    });
  }

  openChat(user: any): void {
    this._messagingService.setActiveUser(user);
  }
}
