import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { InterestsComponent } from '../../auth/interests/interests.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';

@Component({
  standalone: true,
  imports: [CommonModule, InterestsComponent, CardComponent, ViewToggleComponent],
  templateUrl: './account.component.html',
})
export class AccountComponent {
  viewOption = 'Myself';
  onOptionChange(selected: string) {
    this.viewOption = selected;
    console.log('Selected option:', selected);
  }
}
