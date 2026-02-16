import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './button.component.html',
  styleUrls: ['./button.component.css'],
})
export class ButtonComponent {
  @Input() text!: string;
  @Input() disabled = false;
  @Input() isLoading?: boolean = false;
  @Input() loaderClass?: string = 'border-white';
  @Input() type = 'button';
  @Input() class = ''; // Additional classes
  @Input() dataCy = '';
  @Input() url?: string = '';
  @Input() click?: () => void;

  get isDisabled(): boolean {
    return this.disabled || this.isLoading === true;
  }
}
