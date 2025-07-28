import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { CommunicationCenterComponent } from '@pages/dashboard/advisor/communication-center/communication-center.component';
import { CalendarModule } from 'primeng/calendar';
import { NewAssignedUserComponent } from './new-assigned-user/new-assigned-user.component';
import { NewOnbaordUsersComponent } from './new-onbaord-users/new-onbaord-users.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [ 
    NewOnbaordUsersComponent, 
    CommunicationCenterComponent, 
    NewAssignedUserComponent, 
    CommonModule, 
    FormsModule, 
    CalendarModule, 
    TranslateModule
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {
  @Output() dateRangeSelected = new EventEmitter<{ start: string; end: string }>();

  selectedRange: 'day' | 'week' | 'month' = 'month'; // Month selected by default
  showPicker = false;
  
  rangeDates: Date[] = [
    new Date(new Date().setMonth(new Date().getMonth() - 1)), // 1 month ago
    new Date() // Today
  ];

  ngOnInit() {
    // Emit initial month range
    this.applyDateRange();
  }

  get startDate(): string {
    return this.formatDate(this.rangeDates[0]);
  }

  get endDate(): string {
    return this.formatDate(this.rangeDates[1]);
  }

  togglePicker() {
    this.showPicker = !this.showPicker;
  }

  applyDateRange() {
    this.showPicker = false;
    this.dateRangeSelected.emit({ 
      start: this.startDate, 
      end: this.endDate 
    });
  }

  updateRange(range: 'day' | 'week' | 'month') {
    this.selectedRange = range;
    const today = new Date();
    let startDate = new Date();

    switch (range) {
      case 'day':
        // Last 24 hours
        startDate = new Date(today.getTime() - (24 * 60 * 60 * 1000));
        break;
      case 'week':
        // Last 7 days
        startDate = new Date(today.getTime() - (7 * 24 * 60 * 60 * 1000));
        break;
      case 'month':
        // Last 30 days
        startDate = new Date(today.getTime() - (30 * 24 * 60 * 60 * 1000));
        break;
    }

    this.rangeDates = [startDate, today];
    this.applyDateRange();
  }

  private formatDate(date: Date): string {
    if (!date) return '';
    const day = date.getDate().toString().padStart(2, '0');
    const month = (date.getMonth() + 1).toString().padStart(2, '0');
    const year = date.getFullYear();
    return `${day}/${month}/${year}`;
  }
}