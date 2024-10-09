import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-view-toggle',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './view-toggle.component.html',
  styleUrls: ['./view-toggle.component.css'],
})
export class ViewToggleComponent {
    @Input() selectedOption: string = 'Myself';
    @Output() optionSelected = new EventEmitter<string>();
    @Input() class: string = '';
    @Input() dropdownClass: string = '';
    dropdownOpen: boolean = false;
    
    options = [
      { value: 'Myself', label: 'Myself', description: 'Only you can see this.', icon: 'lock' },
      { value: 'Contacts', label: 'Contacts', description: 'Connections from this platform.', icon: 'group' },
      { value: 'All', label: 'All', description: 'Anyone on or off from this platform.', icon: 'globe' }
    ];

    selectOption(option: string) {
      this.selectedOption = option;
      this.optionSelected.emit(option);
      this.dropdownOpen = false; // Close the dropdown after selection
      console.log("Selected option:", option); // Log selected option
    }
}
