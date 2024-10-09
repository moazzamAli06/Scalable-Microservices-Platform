import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';


@Component({
  standalone: true,
  imports: [CommonModule],
  templateUrl: './business-company.component.html',
})
export class BusinessCompanyComponent {
  @Input() username!: string;
}
