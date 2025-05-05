/* eslint-disable @angular-eslint/no-output-on-prefix */
import { Component, Input } from '@angular/core';
import { ConnectedUser, NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { common, storage } from '@lib/utils';
import { SubscriptionType } from '@lib/enums/network.enum';

@Component({
  selector: 'app-user-chat',
  standalone: true,
  imports: [CommonModule, TranslateModule, RouterModule],
  templateUrl: './user-chat.component.html',
  styleUrls: ['./user-chat.component.css'],
})
export class UserChatComponent {
  @Input() user!: NetworkItem; // URL of the profile image
  @Input() searchType?: number;
  @Input() isLoading?: boolean;
  commonUtils = common;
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
    this.user = {
      ...user,
      unreadMessageCount: 0,
    };
    this._messagingService.setActiveUser(user);
  }
}
