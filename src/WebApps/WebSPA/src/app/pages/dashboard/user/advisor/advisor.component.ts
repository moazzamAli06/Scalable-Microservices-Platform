import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ChatboxComponent } from '@lib/components/shared/chatbox/chatbox.component';
import { NetworkItem } from '@lib/interfaces';
import { ChatService, UserService } from '@lib/services';
import { common } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-advisor',
  standalone: true,
  imports: [CommonModule, RouterModule, ChatboxComponent, TranslateModule],
  templateUrl: './advisor.component.html',
  styleUrls: ['./advisor.component.css'],
})
export class AdvisorComponent implements OnInit, OnDestroy {
  @ViewChild(ChatboxComponent) chatboxComponent!: ChatboxComponent;
  private destroy$ = new Subject<void>();
  advisorDetails: NetworkItem | null = null;
  commonUtils = common;
  advisorId = '';

  constructor(private userService: UserService, private chatService: ChatService) {}

  ngOnInit(): void {
    this.userService.user$.pipe(takeUntil(this.destroy$)).subscribe(user => {
      if (user?.advisorId) {
        this.advisorId = user.advisorId;
        this.userService
          .getOtherUserProfile(user.advisorId)
          .pipe(takeUntil(this.destroy$))
          .subscribe(advisor => {
            if (advisor.success) {
              this.advisorDetails = advisor.data as unknown as NetworkItem;
              this.chatService.initializeChat(this.advisorDetails.id);
            }
          });
      }
    });
  }

  onSendMessage(message: string): void {
    if (this.advisorDetails) {
      this.chatService.sendMessage(this.advisorDetails.id, message);
    }
  }

  onScrollUp(event: any): void {
    const scrollTop = event.target.scrollTop;
    if (scrollTop === 0 && this.advisorDetails) {
      this.chatService.loadPreviousMessages(this.advisorDetails.id);
    }
  }

  ngOnDestroy(): void {
    if (this.advisorId) {
      this.chatService.clearChatState(this.advisorId);
    }
    this.destroy$.next();
    this.destroy$.complete();
  }
}
