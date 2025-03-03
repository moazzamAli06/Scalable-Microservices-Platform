import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { UserCardComponent } from '@pages/dashboard/user/community/user-card/user-card.component';
import { PanelModule } from 'primeng/panel';

@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule, PanelModule, UserCardComponent],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css']
})
export class NewAssignedUserComponent {
  isExpanded: boolean = false; 

  toggleSection() {
    this.isExpanded = !this.isExpanded;
  }
}

