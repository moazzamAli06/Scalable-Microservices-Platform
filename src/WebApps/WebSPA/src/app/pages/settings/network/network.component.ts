import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { CardComponent } from '@lib/components/shared/card/card.component';
import { FiltersComponent } from '@lib/components/shared/filters/filters.component';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-network',
  standalone: true,
  imports: [CommonModule, FormsModule, ButtonComponent, TranslateModule, FiltersComponent, CardComponent, RouterModule],
  templateUrl: './network.component.html',
})
export class NetworkComponent {
  networkType = 'community';
  search = '';
}
