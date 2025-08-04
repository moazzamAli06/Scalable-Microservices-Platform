import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { SubscriptionType } from '@lib/enums/network.enum';
import { NetworkItem } from '@lib/interfaces';
import { MessagingService, NetworkService } from '@lib/services';
import { storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { AccordionModule } from 'primeng/accordion';
import { PanelModule } from 'primeng/panel';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule, PanelModule, UserCardComponent, AccordionModule, TranslateModule],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css'],
})
export class NewAssignedUserComponent implements OnInit, OnDestroy {
  isExpanded: boolean = true;
  activeTab: SubscriptionType = SubscriptionType.Premium;
  activeIndex: number | undefined = 0;
  destroy$ = new Subject<void>();
  totalRecords: number = 0;
  freemiumUsers: NetworkItem[] = [];
  premiumUsers: NetworkItem[] = [];

  constructor(private _networkService: NetworkService, private _messageService: MessagingService) {}

  ngOnInit(): void {
    this._messageService.isMessageSent$.pipe(takeUntil(this.destroy$)).subscribe(userId => {
      if (userId) {
        if (this.activeTab === SubscriptionType.Premium) {
          this.premiumUsers = this.premiumUsers.filter(user => user.id !== userId);
        } else {
          this.freemiumUsers = this.freemiumUsers.filter(user => user.id !== userId);
        }
      }
    });

    this._networkService
      .getAdvisorUncontectedEntrepreneurs(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          const data = response.data as unknown as NetworkItem[];
          this.totalRecords = data.length;
          this.freemiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Freemium);
          this.premiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Premium);
        }
      });
  }

  setTab(tab: SubscriptionType): void {
    this.activeTab = tab;
  }

  toggleSection() {
    this.isExpanded = !this.isExpanded;
  }

  activeIndexChange(event: any) {
    this.activeIndex = event;
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
