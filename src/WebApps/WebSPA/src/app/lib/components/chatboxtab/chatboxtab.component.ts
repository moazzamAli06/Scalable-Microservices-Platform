import { Component, OnInit } from '@angular/core';
import { MessagingService } from '@lib/services';
import { NetworkUser } from '@lib/interfaces';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-chatboxtab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './chatboxtab.component.html',
  styleUrl: './chatboxtab.component.css'
})
export class ChatboxtabComponent implements OnInit{
  isCollapsed = true;
  activeUser: NetworkUser | null = null;
  newMessage = '';

  constructor(private messagingService: MessagingService) {}

  ngOnInit() {
    this.messagingService.getActiveUser().subscribe((user) => {
      this.activeUser = user;
    });
  }

  sendMessage() {
    if (this.activeUser && this.newMessage.trim()) {
      this.activeUser.messages.push({
        sender: 'Me',
        content: this.newMessage,
        timestamp: new Date(),
      });
      this.newMessage = '';
    }
  }

  activeChatUser: any = {
    name: 'Albert White',
  };

  toggleCollapse() {
    this.isCollapsed = !this.isCollapsed;
  }

  closeChat() {
    console.log('Chat closed');
  }
}
