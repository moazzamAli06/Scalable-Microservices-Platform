import { CommonModule } from '@angular/common';
import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';

@Component({
  selector: 'app-view-toggle',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './view-toggle.component.html',
  styleUrls: ['./view-toggle.component.css'],
})
export class ViewToggleComponent implements OnInit {
  @Input() selectedOption = '';
  @Output() optionSelected = new EventEmitter<{ option: string; for: string }>();
  @Input() class = '';
  @Input() for = '';
  @Input() dropdownClass = '';
  dropdownOpen = false;

  ngOnInit(): void {
    this.class = this.for === 'email' ? ' bg-transparent ' : ' bg-white ';
  }
  options = [
    { value: '0', label: 'Myself', description: 'Only you can see this.', icon: 'lock' },
    { value: '1', label: 'Contacts', description: 'Connections from this platform.', icon: 'group' },
    { value: '2', label: 'All', description: 'Anyone on or off from this platform.', icon: 'globe' },
  ];

  selectOption(option: string): void {
    this.selectedOption = option;
    this.optionSelected.emit({ option: option, for: this.for });
    this.dropdownOpen = false; // Close the dropdown after selection
    console.log('Selected option:', option, this.for); // Log selected option
  }
}
