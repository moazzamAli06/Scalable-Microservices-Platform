import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './confirm-dialog.component.html',
  styleUrls: ['./confirm-dialog.component.css']
})
export class ConfirmDialogComponent {
  @Input() message?: string;        
  @Input() title?: string;          
  @Input() isVisible: boolean = true;  
  @Input() confirmButtonText: string = this.translate.instant('confirmDialog.confirm');
  @Input() cancelButtonText: string = this.translate.instant('confirmDialog.cancel');
  @Output() onConfirm = new EventEmitter<void>();  
  @Output() onCancel = new EventEmitter<void>();  

  constructor(private translate: TranslateService){

  }
  confirm() {
    this.onConfirm.emit();
  }

  cancel() {
    this.onCancel.emit();
  }
}