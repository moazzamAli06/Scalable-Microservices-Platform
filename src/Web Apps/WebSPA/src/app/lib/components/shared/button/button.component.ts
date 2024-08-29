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
}
