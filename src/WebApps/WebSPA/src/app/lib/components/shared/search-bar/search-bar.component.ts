import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-search-bar',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search-bar.component.html',
  styleUrls: ['./search-bar.component.css'],
})
export class SearchBarComponent {
  // Emit search input back to parent
  @Input() search: string = '';
  @Input() parentClass?: string = '';
  @Input() classes?: string = 'bg-grayLight';
  @Input() disabled: boolean = false;
  @Input() placeholder?: string = 'Search';
  @Input() maxlength: number | null = null;// maxlength input
  @Output() searchInput = new EventEmitter<string>();

  // Fires when input is typed
  handleInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value.trim();
    this.searchInput.emit(value);
  }
}
