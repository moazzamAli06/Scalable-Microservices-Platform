// src/app/lib/components/shared/member-card/member-card.component.ts
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { AssociatedUser } from '@lib/interfaces/company.interface';
import { AssociatedUserTypePipe } from '@lib/pipes/associated-user-type.pipe';
import { CompanyService, ErrorHandlerService } from '@lib/services';
import { common } from '@lib/utils';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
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
    FormsModule,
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
  @Output() defaultPositionChanged = new EventEmitter<void>();

  commonUtils = common;
  editingPositionUserId: string | null = null;
  positionDraft = '';
  isDefaultDraft = false;
  isSavingPosition = false;

  constructor(
    private readonly _companyService: CompanyService,
    private readonly _notificationService: ErrorHandlerService,
    private translate: TranslateService
  ) {}

  /** --------------------------------------------------------------------
   *  Split users into Admins (SuperAdmin + Admin) and Members (Member + Contributor)
   *  The current user is **always placed first** in the appropriate list.
   *  -------------------------------------------------------------------- */
  get admins(): AssociatedUser[] {
    const adminList = this.associatedUsers.filter(
      u =>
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

  isCurrentUser(user: AssociatedUser): boolean {
    return user.userId === this.currentUserId;
  }

  beginPositionEdit(user: AssociatedUser): void {
    if (!this.isCurrentUser(user)) {
      return;
    }
    this.editingPositionUserId = user.userId;
    this.positionDraft = user.position ?? '';
    this.isDefaultDraft = user.isDefault ?? false;
  }

  cancelPositionEdit(): void {
    this.editingPositionUserId = null;
    this.positionDraft = '';
    this.isDefaultDraft = false;
    this.isSavingPosition = false;
  }

  savePosition(user: AssociatedUser): void {
    if (!this.companyId || !this.isCurrentUser(user) || this.isSavingPosition) {
      return;
    }

    const cleanedPosition = (this.positionDraft ?? '').trim();
    const payload: AssociatedUser = {
      userId: user.userId,
      companyId: this.companyId,
      associatedUserType: user.associatedUserType,
      position: cleanedPosition.length ? cleanedPosition : null,
    };

    this.isSavingPosition = true;
    this._companyService.updateUserAssociationInCompany(payload).subscribe({
      next: response => {
        if (response.success) {
          const updatedPosition = payload.position ?? null;
          const targetIndex = this.associatedUsers.findIndex(u => u.userId === user.userId);
          const associatedUserId = response.data?.id || user.id;
          
          if (targetIndex > -1) {
            this.associatedUsers[targetIndex] = {
              ...this.associatedUsers[targetIndex],
              position: updatedPosition,
              id: associatedUserId || this.associatedUsers[targetIndex].id,
            };
          }

          // If checkbox is checked and we have an id, set as default position
          if (this.isDefaultDraft && associatedUserId && cleanedPosition.length > 0) {
            this._companyService.setDefaultPosition(associatedUserId).subscribe({
              next: defaultResponse => {
                this.isSavingPosition = false;
                if (defaultResponse.success) {
                  // Update all users to reflect the new default
                  this.associatedUsers.forEach(u => {
                    u.isDefault = u.id === associatedUserId;
                  });
                  // Emit event to notify parent component to re-sort companies
                  this.defaultPositionChanged.emit();
                  this._notificationService.showMessage({
                    severity: 'success',
                    summary: '',
                    detail: this.translate.instant('memberCard.positionDefaultSettingUpdateSuccess'),
                  });
                } else {
                  this._notificationService.showMessage({
                    severity: 'success',
                    summary: '',
                    detail: this.translate.instant('memberCard.positionUpdatedSuccess'),
                  });
                }
                this.cancelPositionEdit();
              },
              error: error => {
                this.isSavingPosition = false;
                this._notificationService.showMessage({
                  severity: 'success',
                  summary: '',
                  detail: this.translate.instant('memberCard.positionUpdatedSuccess'),
                });
                this.cancelPositionEdit();
              },
            });
          } else {
            this.isSavingPosition = false;
            this._notificationService.showMessage({
              severity: 'success',
              summary: '',
              detail: this.translate.instant('memberCard.positionUpdatedSuccess'),
            });
            this.cancelPositionEdit();
          }
        } else {
          this.isSavingPosition = false;
          this._notificationService.showMessage({
            severity: 'error',
            summary: '',
            detail: this.translate.instant('memberCard.positionUpdatedFailed'),
          });
        }
      },
      error: error => {
        this.isSavingPosition = false;
        this._notificationService.showMessage({
          severity: 'error',
          summary: '',
          detail: error?.error?.message ?? this.translate.instant('memberCard.positionUpdatedFailed'),
        });
      },
    });
  }
}