import { Component } from '@angular/core';
import { CompanyCardComponent } from '@lib/components/shared/company-card/company-card.component';

@Component({
  selector: 'app-company-card-template',
  standalone: true,
  imports: [CompanyCardComponent],
  templateUrl: './company-card-template.component.html',
  styleUrl: './company-card-template.component.css'
})
export class CompanyCardTemplateComponent {

}
