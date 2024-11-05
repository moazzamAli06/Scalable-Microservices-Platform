import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FiltersComponent } from '@lib/components/shared/filters/filters.component';
import { PaginationComponent } from '@lib/components/shared/pagination/pagination.component';
import { TranslateModule } from '@ngx-translate/core';
import { Filter } from '@lib/interfaces';
import { DropdownModule } from 'primeng/dropdown';
@Component({
  selector: 'app-network',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ButtonComponent,
    TranslateModule,
    FiltersComponent,
    CardComponent,
    RouterModule,
    PaginationComponent,
    DropdownModule,
  ],
  templateUrl: './network.component.html',
})
export class NetworkComponent {
  sortingOptions = [
    { name: 'Alphabetically', code: 'AB' },
    { name: 'Recently Added', code: 'RA' },
    { name: 'Popularity', code: 'PO' },
    { name: 'Distance', code: 'DI' },
  ];
  selectedFilters: Filter[] = [];
  filters = [
    { title: 'Type', options: ['Founder', 'Investor', 'Employee', 'Advisor', 'Business Partner'] },
    { title: 'Position', showInput: true, options: ['CEO', 'CTO', 'Developer'] },
    // { title: 'Location', options: ['New York', 'San Francisco', 'Remote'] },
  ];
  selectedSort = 'AB';
  networkType = 'community';
  search = '';
  currentPage = 1;
  itemsPerPage = 10;
  totalItems = 100; // For example, set the total items count from an API
  totalPages = Math.ceil(this.totalItems / this.itemsPerPage);

  onPageChange(page: number): void {
    this.currentPage = page;
    console.log('Page changed to:', page);
    // Perform your logic here, e.g., fetch new items for the current page
  }

  onFilterChange(filter: Filter[]): void {
    this.selectedFilters = filter;
    console.log('Filter changed to:', filter);
    // Perform your logic here, e.g., fetch new items based on the selected filters
  }
}
