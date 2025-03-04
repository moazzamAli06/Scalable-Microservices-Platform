import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { PanelModule } from 'primeng/panel';
import { AccordionModule } from 'primeng/accordion';
import { NetworkService } from '@lib/services';
import { Subject, takeUntil } from 'rxjs';
import { storage } from '@lib/utils';
import { ConnectedUser } from '@lib/interfaces';
import { SubscriptionType } from '@lib/enums/network.enum';
@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule, PanelModule, UserCardComponent, AccordionModule],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css'],
})
export class NewAssignedUserComponent implements OnInit, OnDestroy {
  isExpanded: boolean = false;
  activeIndex: number | undefined = undefined;
  destroy$ = new Subject<void>();
  totalRecords: number = 0;
  freemiumUsers: ConnectedUser[] = [];
  premiumUsers: ConnectedUser[] = [];

  user: any = {
    id: '1',
    email: 'test@gmail.com',
    name: 'Chloe Tyron',
    headline: 'CEO',
    businessCompanyName: 'Facebook',
  };

  constructor(private _networkService: NetworkService) {}

  ngOnInit(): void {
    this._networkService
      .getAdvisorUncontectedEntrepreneurs(storage.getUserId())
      .pipe(takeUntil(this.destroy$))
      .subscribe(response => {
        if (response.success) {
          const data = response.data as unknown as ConnectedUser[];
          this.totalRecords = data.length;
          this.freemiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Freemium);
          this.premiumUsers = data.filter(user => user.subscriptionType === SubscriptionType.Premium);
        }
      });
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
