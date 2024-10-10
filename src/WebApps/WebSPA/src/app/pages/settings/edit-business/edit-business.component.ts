import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { ViewToggleComponent } from '@lib/components/shared/view-toggle/view-toggle.component';


@Component({
  standalone: true,
  imports: [CommonModule, RouterModule, CardComponent, ViewToggleComponent],
  templateUrl: './edit-business.component.html',
})
export class EditBusinessComponent {
  @Input() username!: string;
}
