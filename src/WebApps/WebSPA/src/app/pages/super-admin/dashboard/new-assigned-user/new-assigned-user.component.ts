import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { AccordionModule } from 'primeng/accordion';

@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule, AccordionModule, UserCardComponent, TranslateModule],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css']
})
export class NewAssignedUserComponent {
  isExpanded: boolean = false;
  activeIndex: number | number[] | null = null; // Updated type
  totalRecords: number = 0;
  premiumUsers: any[] = [];
  freemiumUsers: any[] = [];

  constructor() {
    this.loadUsers();
  }

  toggleSection() {
    this.isExpanded = !this.isExpanded;
  }

  // Updated method to handle both number and number[] types
  activeIndexChange(event: number | number[] | null) {
    if (Array.isArray(event)) {
      // Handle array case (multiple panels can be open)
      this.activeIndex = event.length > 0 ? event[0] : null;
    } else {
      // Handle number or null case
      this.activeIndex = event;
    }
  }

  private loadUsers() {
    // Replace with actual data loading
    this.premiumUsers = this.getPremiumUsers();
    this.freemiumUsers = this.getFreemiumUsers();
    this.totalRecords = this.premiumUsers.length + this.freemiumUsers.length;
  }

  private getPremiumUsers(): any[] {
    return [
      { id: 1, name: 'Premium User 1', type: 'premium' },
      { id: 2, name: 'Premium User 2', type: 'premium' }
    ];
  }

  private getFreemiumUsers(): any[] {
    return [
      { id: 3, name: 'Freemium User 1', type: 'freemium' },
      { id: 4, name: 'Freemium User 2', type: 'freemium' },
      { id: 5, name: 'Freemium User 3', type: 'freemium' }
    ];
  }
}