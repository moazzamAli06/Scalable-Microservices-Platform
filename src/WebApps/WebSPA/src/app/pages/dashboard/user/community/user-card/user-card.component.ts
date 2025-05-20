/* eslint-disable @angular-eslint/no-output-on-prefix */
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NetworkItem } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { TranslateModule } from '@ngx-translate/core';
import { RouterModule } from '@angular/router';
import { common } from '@lib/utils';

@Component({
  selector: 'app-user-card',
  standalone: true,
  imports: [CommonModule, ButtonComponent, TranslateModule, RouterModule],
  templateUrl: './user-card.component.html',
  styleUrls: ['./user-card.component.css'],
})
export class UserCardComponent {
  @Input() user!: NetworkItem; // URL of the profile image
  @Input() searchType?: number | null = null;
  @Input() isLoading?: boolean;
  @Input() advisorDashboard?: boolean;
  @Input() isEntrepreneur?: boolean = false;
  @Output() onAccept = new EventEmitter<string>();
  @Output() onReject = new EventEmitter<string>();
  @Output() onConnect = new EventEmitter<string>();
  common = common;
  constructor(private _messagingService: MessagingService) {}
  accept(id: string | undefined): void {
    this.onAccept.emit(id);
  }

  reject(id: string | undefined): void {
    this.onReject.emit(id);
  }

  connect(id: string | undefined): void {
    this.onConnect.emit(id);
  }

  openChat(user: any, isWelcomeMessage: boolean = false): void {
    let activeUser = user;
    if (isWelcomeMessage) {
      this._messagingService.setSendWelcomeMessage(true);
    }
    if (this.isEntrepreneur) {
      this._messagingService.triggerAdvisorChatTab();
    }
    this._messagingService.setActiveUser(activeUser);
  }
}
