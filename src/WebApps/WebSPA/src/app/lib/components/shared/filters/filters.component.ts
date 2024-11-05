import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CardComponent } from '../card/card.component';
import { AccordionModule } from 'primeng/accordion';
import { Filter } from '@lib/interfaces';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-filters',
  standalone: true,
  imports: [CardComponent, AccordionModule, CommonModule, FormsModule],
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css',
})
export class FiltersComponent {
  searchFilter = '';
  @Input() filters: any[] = [];
  @Input() selectedFilters: Filter[] = [];
  @Output() filterChange = new EventEmitter<any>();

  /* onFilterChange(filter: any): void {
    this.filterChange.emit(filter);
  } */

  isSelected(type: string, option: string): boolean {
    const filter = this.selectedFilters.find(f => f.type === type);
    return filter ? filter.values.includes(option) : false;
  }

  onFilterChange(type: string, option: string, $event: Event): void {
    let filter = this.selectedFilters.find(f => f.type === type);
    if (!filter) {
      filter = { type, values: [] };
      this.selectedFilters.push(filter);
    }

    if (($event.target as HTMLInputElement).checked) {
      filter.values.push(option);
    } else {
      filter.values = filter.values.filter(v => v !== option);
      if (filter.values.length === 0) {
        this.selectedFilters = this.selectedFilters.filter(f => f.type !== type);
      }
    }

    this.filterChange.emit(this.selectedFilters);
  }
}
