import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { ImageCroppedEvent, ImageCropperComponent } from 'ngx-image-cropper';
import { DialogModule } from 'primeng/dialog';
import { FileUploadModule } from 'primeng/fileupload';
import { ButtonComponent } from '../button/button.component';

@Component({
  selector: 'app-image-cropper',
  standalone: true,
  imports: [DialogModule, CommonModule, ImageCropperComponent, FileUploadModule, ButtonComponent, TranslateModule],
  templateUrl: './image-cropper.component.html',
  styleUrl: './image-cropper.component.css',
})
export class ImgCropperComponent {
  @Input() visible = false;
  @Input() roundCropper = false;
  @Output() croppedFile = new EventEmitter<{ file: File; base64Image: string }>();
  @Output() closeModal = new EventEmitter<void>();

  @Input() imageChangedEvent: any = null; // Holds the event for the selected image
  croppedImage: string | null = null; // Base64 string for the cropped image
  fileName = ''; // Holds the original file name

  onUpload(event: Event): void {
    const input = event.target as HTMLInputElement;

    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.fileName = file.name; // Store file name
      this.imageChangedEvent = event; // Pass the event to the cropper
    }
  }

  onImageCropped(event: ImageCroppedEvent): void {
    if (event.blob) {
      const reader = new FileReader();
      reader.readAsDataURL(event.blob); // Convert blob to Base64
      // eslint-disable-next-line @typescript-eslint/explicit-function-return-type
      reader.onloadend = () => {
        this.croppedImage = reader.result as string; // Store Base64 string
      };
    }
  }

  saveCroppedImage(): void {
    if (this.croppedImage) {
      const file = this.base64ToFile(this.croppedImage, this.fileName);
      this.croppedFile.emit({ file, base64Image: this.croppedImage }); // Emit the cropped file for API upload
    }
    this.onClose();
  }

  onClose(): void {
    this.visible = false;
    this.imageChangedEvent = null; // Reset file selection
    this.croppedImage = null; // Clear cropped image
    this.closeModal.emit(); // Notify parent about modal closure
  }

  private base64ToFile(base64: string, filename: string): File {
    const arr = base64.split(',');
    const mime = arr[0].match(/:(.*?);/)?.[1] || '';
    const bstr = atob(arr[1]);
    let n = bstr.length;
    const u8arr = new Uint8Array(n);

    while (n--) {
      u8arr[n] = bstr.charCodeAt(n);
    }

    return new File([u8arr], filename, { type: mime });
  }
}
