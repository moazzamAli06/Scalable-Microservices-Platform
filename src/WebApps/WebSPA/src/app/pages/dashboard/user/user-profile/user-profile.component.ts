import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RouterModule } from '@angular/router';
import { NetworkItem } from '@lib/interfaces';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [RouterModule],
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css',
})
export class UserProfileComponent {
  @Input() user!: NetworkItem;
  @Input() buttonLabel: string = 'Connect';
  @Input() isLoading: boolean = false;
  @Output() onConnect = new EventEmitter<void>();

  connect(): void {
    this.onConnect.emit();
  }
}
