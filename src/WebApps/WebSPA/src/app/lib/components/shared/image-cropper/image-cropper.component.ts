import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ImageCroppedEvent, ImageCropperComponent } from 'ngx-image-cropper';
import { DialogModule } from 'primeng/dialog';
import { FileUploadModule } from 'primeng/fileupload';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'app-image-cropper',
  standalone: true,
  imports: [DialogModule, CommonModule, ImageCropperComponent, FileUploadModule, ButtonComponent],
  templateUrl: './image-cropper.component.html',
  styleUrl: './image-cropper.component.css',
})
export class ImgCropperComponent {
  @Input() visible = false;
  @Input() imageChangedEvent: any = '';
  @Output() croppedFile = new EventEmitter<File>();
  @Output() closeModal = new EventEmitter<void>();
  private croppedImage: File | undefined;
  private fileName = '';

  onImageCropped(event: ImageCroppedEvent): void {
    if (event.blob) {
      this.croppedImage = new File([event.blob], this.fileName, { type: event.blob.type });
      // this.croppedFile.emit(croppedFile);
    }
  }

  onClose(): void {
    this.closeModal.emit();
  }

  /*  ngOnChanges(): void {
    if (this.imageChangedEvent?.target?.files?.[0]) {
      this.fileName = this.imageChangedEvent.target.files[0].name; // Store original file name
    }
  } */

  onUpload(event: any): void {
    this.imageChangedEvent = event;
  }

  onSave(): void {
    this.croppedFile.emit(this.croppedImage);
  }
}
