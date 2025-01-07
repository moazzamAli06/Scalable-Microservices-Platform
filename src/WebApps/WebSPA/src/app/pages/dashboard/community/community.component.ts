import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ButtonComponent } from "../../../lib/components/shared/button/button.component";

@Component({
  selector: 'app-community',
  standalone: true,
    imports: [CommonModule, ButtonComponent],
  templateUrl: './community.component.html',
  styleUrls: ['./community.component.css'],
})
export class CommunityComponent {
  activeTab: 'all' | 'unread' = 'all';

  users = [
    {
      profileImage: 'assets/images/user1.jpg',
      name: 'Albert White',
      role: 'CEO at Megasoft',  
    },
    {
      profileImage: 'assets/images/user2.jpg',
      name: 'Maria Latin',
      role: 'CEO at Megasoft',
    },
  ];
  setTab(tab: 'all' | 'unread') {
    this.activeTab = tab;
  }
}
