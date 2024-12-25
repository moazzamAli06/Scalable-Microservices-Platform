import { Injectable } from '@angular/core';
import { MessageService } from 'primeng/api';

@Injectable({
  providedIn: 'root',
})
export class ErrorHandlerService {
  constructor(private messageService: MessageService) {}
  showMessage(msg: { severity: string; summary: string; detail: string }): void {
    // this.showMessage({ severity: 'success', summary: 'Success', detail: message });

    this.messageService.add(msg);

    // Automatically clear the message after 500ms
    setTimeout(() => {
      this.clearMessages();
    }, 5000);
  }

  clearMessages(): void {
    this.messageService.clear();
  }
}
