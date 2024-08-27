import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './button.component.html',
  styleUrls: ['./button.component.css'],
})
export class ButtonComponent {
  @Input() text!: string;
  @Input() disabled = false;
  @Input() type = 'button';
  @Input() class = ''; // Additional classes
  @Input() dataCy = '';
  @Input() url?: string = '';
  @Input() click?: () => void;

  // Default classes for the button
  btnClass = 'btn rounded-lg border-0 bg-primary py-4 font-semibold text-white hover:bg-opacity-80';

  linkClass = 'btn font-semibold text-primary hover:text-opacity-80 hover:bg-opacity-80';

  get btnClasses(): string {
    // Combine default classes with any additional classes passed as input
    return `${this.class} ${this.btnClass}`;
  }

  get linkClasses(): string {
    // Combine default classes with any additional classes passed as input
    return `${this.class} ${this.linkClass}`;
  }
}
