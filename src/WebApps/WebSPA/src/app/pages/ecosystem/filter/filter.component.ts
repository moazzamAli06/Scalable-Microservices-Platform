import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InvestmentPreference } from '@lib/enums/investment-preference.enum';
import { InvestmentSize } from '@lib/enums/investment-size.enum';
import { InvestmentStage } from '@lib/enums/investment-stage.enum';
import { SortingType } from '@lib/enums/network.enum';
import { Category, CompanyFilter, Industry } from '@lib/interfaces';
import { TranslateModule } from '@ngx-translate/core';
import { FloatLabelModule } from 'primeng/floatlabel';
import { MultiSelectModule } from 'primeng/multiselect';

@Component({
  selector: 'app-filter',
  standalone: true,
  imports: [FormsModule, MultiSelectModule, FloatLabelModule, TranslateModule],
  templateUrl: './filter.component.html',
})
export class FilterComponent {
  @Output() filterChange = new EventEmitter<CompanyFilter>();
  @Input() industries: Industry[] = [];
  @Input() categories: Category[] = [];

  selectedCategory: string[] = [];
  selectedIndustries: string[] = [];
  selectedOptions: {
    preference: InvestmentPreference | null;
    size: InvestmentSize | null;
    stage: InvestmentStage | null;
  } = {
    preference: null,
    size: null,
    stage: null
  };
  
  accordionStates: Record<string, boolean> = {
    category: true,
    industry: true,
    preference: true,
    size: true,
    stage: true,
  };

  toggleAccordion(section: string) {
    this.accordionStates[section] = !this.accordionStates[section];
  }

  isAccordionOpen(section: string): boolean {
    return this.accordionStates[section];
  }

  isSelected(section: keyof typeof this.selectedOptions, value: number): boolean {
    return this.selectedOptions[section] === value;
  }

  toggleOption<K extends keyof typeof this.selectedOptions>(
    section: K,
    value: typeof this.selectedOptions[K],
    event: MouseEvent
  ): void {
    // Prevent default radio button behavior
    event.preventDefault();
    
    // If the clicked option is already selected, unselect it
    if (this.selectedOptions[section] === value) {
      this.selectedOptions[section] = null;
    } else {
      // Otherwise, select the new option
      this.selectedOptions[section] = value;
    }
    this.emitFilter();
  }

  onCategoryChange(event: any) {
    this.selectedCategory = event.value;
    if (event.value.length) {
      this.selectedCategory = event.value.map((x: { id: string }) => x.id);
    }
    this.emitFilter();
  }

  onIndustryChange(event: any) {
    this.selectedIndustries = event.value;
    if (event.value.length) {
      this.selectedIndustries = event.value.map((x: { id: string }) => x.id);
    }
    this.emitFilter();
  }

  private emitFilter() {
    const filter: CompanyFilter = {
      categoryIds: this.selectedCategory,
      industryIds: this.selectedIndustries,
      investmentStage: this.selectedOptions.stage,
      investmentSize: this.selectedOptions.size,
      investmentPreference: this.selectedOptions.preference,
      searchQuery: null,
      pageNumber: 1,
      pageSize: 10,
      sortBy: SortingType.AlphabeticAsc,
      onlyFavourites: false,
      userId: '',
    };
    this.filterChange.emit(filter);
  }
}
