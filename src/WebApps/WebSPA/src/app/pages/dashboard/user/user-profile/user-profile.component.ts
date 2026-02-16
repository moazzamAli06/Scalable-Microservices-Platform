import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { NetworkItem } from '@lib/interfaces';
import { common } from '@lib/utils';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [RouterModule, ButtonComponent, CommonModule, TranslateModule],
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css',
})
export class UserProfileComponent {
  @Input() user!: NetworkItem;
  common = common;
  @Input() buttonLabel: string = 'Connect';
  @Input() isLoading: boolean = false;
  @Output() onConnect = new EventEmitter<void>();

  connect(): void {
    this.onConnect.emit();
  }
}
