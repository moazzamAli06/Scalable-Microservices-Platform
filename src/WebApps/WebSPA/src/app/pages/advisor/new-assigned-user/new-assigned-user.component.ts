import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { PanelModule } from 'primeng/panel';
import { UserCardComponent } from "../../dashboard/community/user-card/user-card.component";

@Component({
  selector: 'app-new-assigned-user',
  standalone: true,
  imports: [CommonModule, PanelModule, UserCardComponent, UserCardComponent],
  templateUrl: './new-assigned-user.component.html',
  styleUrls: ['./new-assigned-user.component.css']
})
export class NewAssignedUserComponent {
  isExpanded: boolean = false; 

  toggleSection() {
    this.isExpanded = !this.isExpanded;
  }
}

