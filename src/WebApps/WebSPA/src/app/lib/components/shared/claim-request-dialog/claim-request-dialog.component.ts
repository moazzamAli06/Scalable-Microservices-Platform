import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CardComponent } from '../card/card.component';

@Component({
  selector: 'app-claim-request-dialog',
  standalone: true,
  imports: [CommonModule, CardComponent],
  templateUrl: './claim-request-dialog.component.html',
})
export class ClaimRequestDialogComponent {
  @Input() isVisible: boolean = false;
  @Input() claimerName?: string;
  @Input() claimerEmail?: string;
  @Input() companyName?: string;
  @Input() requestDate?: string;
  @Output() onApprove = new EventEmitter<void>();
  @Output() onReject = new EventEmitter<void>();
  @Output() onClose = new EventEmitter<void>();

  approve() {
    this.onApprove.emit();
  }

  reject() {
    this.onReject.emit();
  }

  close() {
    this.onClose.emit();
  }
}