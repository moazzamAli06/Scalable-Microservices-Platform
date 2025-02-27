import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css']
})
export class NewAssignedUserComponent {
  isExpanded: boolean = false; 

  toggleSection() {
    this.isExpanded = !this.isExpanded;
  }
}

