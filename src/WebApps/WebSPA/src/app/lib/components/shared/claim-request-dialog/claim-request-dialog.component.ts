import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Company, UserProfile } from '@lib/interfaces';
import { common } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';
@Component({
  selector: 'app-claim-request-dialog',
  standalone: true,
  imports: [CommonModule, CardComponent, TranslateModule],
  templateUrl: './claim-request-dialog.component.html',
})
export class ClaimRequestDialogComponent {
  commonUtils = common;
  @Input() isVisible: boolean = false;
  @Input() userInfo?: UserProfile;
  @Input() companyInfo?: Company;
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