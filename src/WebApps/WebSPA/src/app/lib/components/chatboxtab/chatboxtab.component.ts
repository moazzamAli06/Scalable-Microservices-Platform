import { AfterViewInit, Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { MessagingService } from '@lib/services';
import { NetworkUser } from '@lib/interfaces';
import { CommonModule } from '@angular/common';

interface SinglePersonChat{

}

@Component({
  selector: 'app-chatboxtab',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './chatboxtab.component.html',
  styleUrl: './chatboxtab.component.css'
})
export class ChatboxtabComponent implements OnInit, AfterViewInit{
  isCollapsed = true;
  activeUser: NetworkUser | null = null;
  newMessage = '';
  @ViewChild('contentContainer', { static: false }) contentContainer!: ElementRef;
  isContentOverflowing = false;

  constructor(private messagingService: MessagingService) {}

  ngOnInit() {
    this.messagingService.getActiveUser().subscribe((user) => {
      this.activeUser = user;
    });
  }

  ngAfterViewInit(): void {
    this.checkContentOverflow();
  }

  checkContentOverflow(): void {
    const contentElement = this.contentContainer.nativeElement;
    this.isContentOverflowing = contentElement.scrollHeight > contentElement.clientHeight;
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
    // console.log('Chat closed');
    this.messagingService.setChatWindowState();
  }
}
