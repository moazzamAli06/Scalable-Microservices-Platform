import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { ButtonComponent } from "../../../lib/components/shared/button/button.component";
import { UserCardComponent } from "./user-card/user-card.component";

@Component({
  selector: 'app-community',
  standalone: true,
  imports: [CommonModule, ButtonComponent, UserCardComponent],
  templateUrl: './community.component.html',
  styleUrls: ['./community.component.css'],
})
export class CommunityComponent {
  activeTab: 'all' | 'unread' = 'all';

  users = [
    {
      profileImage: 'https://picsum.photos/200',
      userName: 'Albert White',
      jobTitle: 'CEO',
      companyName: 'Megasoft',
    },
    {
      profileImage: 'https://picsum.photos/200',
      userName: 'Maria Latin',
      jobTitle: 'Software Engineer',
      companyName: 'TechCorp',
    },
    {
      profileImage: 'https://picsum.photos/200',
      userName: 'Maria Latin',
      jobTitle: 'Software Engineer',
      companyName: 'TechCorp',
    },
    {
      profileImage: 'https://picsum.photos/200',
      userName: 'Maria Latin',
      jobTitle: 'Software Engineer',
      companyName: 'TechCorp',
    },
  ];

  setTab(tab: 'all' | 'unread') {
    this.activeTab = tab;
  }
}
