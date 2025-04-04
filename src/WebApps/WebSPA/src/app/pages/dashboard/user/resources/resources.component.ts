import { Component } from '@angular/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';

@Component({
  selector: 'app-resources',
  standalone: true,
  imports: [ButtonComponent],
  templateUrl: './resources.component.html',
  styleUrl: './resources.component.css',
})
export class ResourcesComponent {}
