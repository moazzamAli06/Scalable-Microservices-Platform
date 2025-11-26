import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { SkeletonLoaderComponent } from '@lib/components/shared/skeleton-loader/skeleton-loader.component';
import { SubscriptionType } from '@lib/enums/network.enum';
import { ConnectedUser, NetworkItem } from '@lib/interfaces';
import { MessagingService, NetworkService } from '@lib/services';
import { common, storage } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { AccordionModule } from 'primeng/accordion';
import { PanelModule } from 'primeng/panel';
import { Subject, takeUntil } from 'rxjs';

@Component({
  selector: 'app-new-onbaord-users',
  standalone: true,
  imports: [
    CommonModule, 
    PanelModule, 
    AccordionModule, 
    ButtonComponent,
    RouterModule,
    CardComponent,
    SkeletonLoaderComponent,
    TranslateModule
  ],
  templateUrl: './new-onbaord-users.component.html',
  styleUrl: './new-onbaord-users.component.css',
})
export class NewOnbaordUsersComponent implements OnInit, OnDestroy {
  isExpanded: boolean = true;
  activeTab: SubscriptionType = SubscriptionType.Premium;
  activeIndex: number | undefined = 0;
  destroy$ = new Subject<void>();
  totalRecords: number = 0;
  freemiumUsers: NetworkItem[] = [];
  premiumUsers: NetworkItem[] = [];
  activeDropdown: string | null = null;
  isLoading = true;
  commonUtils = common;
  totalItems = 0; // For example, set the total items count from an API
  networkRecords: NetworkItem[] | ConnectedUser[] = [];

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

    this.loadUsers();
  }

  loadUsers(): void {
    this.isLoading = true;
    this._networkService
      .getAdvisorUncontectedEntrepreneurs(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          if (response.success) {
            const data = response.data as unknown as NetworkItem[];
            this.totalRecords = data.length;
            this.freemiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Freemium);
            this.premiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Premium);
          }
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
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

  toggleDropdown(id: string): void {
    this.activeDropdown = this.activeDropdown === id ? null : id;
  }

  assignAdvisor(userId: string): void {
    //console.log('Assigning advisor to user:', userId);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}