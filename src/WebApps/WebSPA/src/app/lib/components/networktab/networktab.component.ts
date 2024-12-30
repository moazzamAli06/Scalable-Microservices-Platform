import { Component, OnInit  } from '@angular/core';
import { ChatboxtabComponent } from '@lib/components';
import { CommonModule } from '@angular/common';
import { MessagingService } from '@lib/services';
import { NetworkUser } from '@lib/interfaces';

@Component({
  selector: 'app-networktab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './networktab.component.html',
  styleUrl: './networktab.component.css'
})
export class NetworktabComponent implements OnInit {
  isCollapsed = true;
  users: NetworkUser[] = [];

  constructor(private messagingService: MessagingService) {}

  ngOnInit() {
    this.users = this.messagingService.getUsers();
  }

  openChat(user: NetworkUser) {
    this.messagingService.setActiveUser(user);
  }

  toggleCollapse() {
    this.isCollapsed = !this.isCollapsed;
  }

  closeMessaging() {
    console.log('Messaging closed');
  }

  
}
