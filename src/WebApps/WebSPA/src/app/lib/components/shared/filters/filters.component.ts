import { Component } from '@angular/core';
import { CardComponent } from '../card/card.component';
import { AccordionModule } from 'primeng/accordion';

@Component({
  selector: 'app-filters',
  standalone: true,
  imports: [CardComponent, AccordionModule],
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css',
})
export class FiltersComponent {}
