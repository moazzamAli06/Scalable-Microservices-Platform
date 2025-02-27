import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
@Component({
  selector: 'app-advisor-tab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './advisor-tab.component.html',
  styleUrl: './advisor-tab.component.css'
})
export class AdvisorTabComponent {
  authenticatedUser: boolean = true;
}
