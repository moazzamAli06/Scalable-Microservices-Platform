import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Industry, CompanyFilter, Category } from '@lib/interfaces';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';
import { SortingType } from '@lib/enums/network.enum';

@Component({
  selector: 'app-filter',
  standalone: true,
  imports: [FormsModule, MultiSelectModule, FloatLabelModule],
  templateUrl: './filter.component.html'
})
export class FilterComponent {
  @Output() filterChange = new EventEmitter<CompanyFilter>();
  @Input() industries: Industry[] = [];
  @Input() categories: Category[] = []; // Add categories input for dynamic category loading

  selectedCategory: string[] = [];
  selectedIndustries: string[] = [];
  selectedOptions: { [section: string]: string | null } = {
    preference: null,
    size: null,
    stage: null
  };

  accordionStates: Record<string, boolean> = {
    category: true,
    industry: true,
    preference: true,
    size: true,
    stage: true
  };

  toggleAccordion(section: string) {
    this.accordionStates[section] = !this.accordionStates[section];
  }

  isAccordionOpen(section: string): boolean {
    return this.accordionStates[section];
  }

  selectOption(section: string, option: string) {
    this.selectedOptions[section] = this.selectedOptions[section] === option ? null : option; // Toggle selection
    this.emitFilter();
  }

  isSelected(section: string, option: string): boolean {
    return this.selectedOptions[section] === option;
  }

  onCategoryChange(event: any) {
    this.selectedCategory = event.target.value;
    if (event.value.length) {
          this.selectedCategory = event.value.map((x: { id: string }) => x.id);
        }
    this.emitFilter();
  }
  
  onIndustryChange(event: any) {
    this.selectedIndustries = Array.from(event.target.selectedOptions, (option: any) => option.value);
    this.emitFilter();
  }

  private emitFilter() {
    const filter: CompanyFilter = {
      categoryIds: this.selectedCategory,
      industryIds: this.selectedIndustries,
      // investmentStage: this.selectedOptions.stage,
      // investmentSize: this.selectedOptions.size,
      // investmentPreference: this.selectedOptions.preference,
      searchQuery: null,
      pageNumber: 1,
      pageSize: 10,
      sortBy: SortingType.AlphabeticAsc,
      onlyFavourites: false,
      userId: ''
    };
    this.filterChange.emit(filter);
  }
}