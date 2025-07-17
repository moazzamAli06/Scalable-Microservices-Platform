import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms'; // Uncomment if using forms

@Component({
  selector: 'app-filter',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './filter.component.html'
})
export class FilterComponent {
  selectedCategory: string = '';
  // Track open state for each accordion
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
// Track selections for each section
selectedOptions: { [section: string]: string[] } = {
  preference: [],
  size: [],
  stage: []
};

// Toggle selection state
toggleSelection(section: string, option: string) {
  if (this.selectedOptions[section].includes(option)) {
    this.selectedOptions[section] = this.selectedOptions[section].filter(item => item !== option);
  } else {
    this.selectedOptions[section].push(option);
  }
}

// Check if an option is selected
isSelected(section: string, option: string): boolean {
  return this.selectedOptions[section].includes(option);
}
onCategoryChange(event: any) {
  this.selectedCategory = event.target.value;
}
}