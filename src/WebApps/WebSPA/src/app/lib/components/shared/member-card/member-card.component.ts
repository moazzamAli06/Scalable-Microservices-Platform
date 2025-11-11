// src/app/lib/components/shared/member-card/member-card.component.ts
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { AssociatedUser } from '@lib/interfaces/company.interface';
import { AssociatedUserTypePipe } from '@lib/pipes/associated-user-type.pipe';
import { common } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';

@Component({
  selector: 'app-member-card',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    TranslateModule,
    CardComponent,
    AssociatedUserTypePipe,
  ],
  templateUrl: './member-card.component.html',
  styleUrl: './member-card.component.css',
})
export class MemberCardComponent {
  @Input({ required: true }) companyId!: string;
  @Input({ required: true }) canEdit!: boolean;
  @Input({ required: true }) associatedUsers!: AssociatedUser[];
  @Input({ required: true }) currentUserId!: string;
  @Input({ required: true }) currentUserName!: string;
  @Input({ required: true }) currentUserImageUrl!: string;
  @Input({ required: true }) currentUserProfileLink?: string | null;

  @Output() broadcastClick = new EventEmitter<Event>();
  @Output() profileClick = new EventEmitter<Event>();

  commonUtils = common;

  /** --------------------------------------------------------------------
   *  Split users into Admins (SuperAdmin + Admin) and Members (Member + Contributor)
   *  The current user is **always placed first** in the appropriate list.
   *  -------------------------------------------------------------------- */
  get admins(): AssociatedUser[] {
    const adminList = this.associatedUsers.filter(
      u =>
        u.associatedUserType === AssociatedUserType.SuperAdmin ||
        u.associatedUserType === AssociatedUserType.Admin
    );
    return this.sortWithCurrentUserFirst(adminList);
  }

  get members(): AssociatedUser[] {
    const memberList = this.associatedUsers.filter(
      u =>
        u.associatedUserType === AssociatedUserType.Member ||
        u.associatedUserType === AssociatedUserType.Contributor
    );
    return this.sortWithCurrentUserFirst(memberList);
  }

  private sortWithCurrentUserFirst(users: AssociatedUser[]): AssociatedUser[] {
    const current = users.find(u => u.userId === this.currentUserId);
    const others = users.filter(u => u.userId !== this.currentUserId);
    return current ? [current, ...others] : others;
  }

  /** --------------------------------------------------------------------
   *  Image handling – respects profileImageVisibility
   *  -------------------------------------------------------------------- */
  getUserImage(user: AssociatedUser): string {
    const imageUrl = user.imageUrl ?? '';
    const shouldShow = user.profileImageVisibility !== false && !!imageUrl;
    return shouldShow
      ? imageUrl
      : this.commonUtils.getAvatarUrl(user.name ?? user.email ?? '');
  }

  /** --------------------------------------------------------------------
   *  Profile link – current user uses the supplied custom link
   *  -------------------------------------------------------------------- */
  getProfileLink(user: AssociatedUser): any[] | string | null {
    return user.userId === this.currentUserId
      ? this.currentUserProfileLink
        ? [this.currentUserProfileLink]
        : null
      : ['/settings/user', user.userId];
  }

  /** --------------------------------------------------------------------
   *  Click handler – emit only for the current user
   *  -------------------------------------------------------------------- */
  onProfileClick(event: Event, user: AssociatedUser): void {
    if (user.userId === this.currentUserId) {
      this.profileClick.emit(event);
    }
  }
}