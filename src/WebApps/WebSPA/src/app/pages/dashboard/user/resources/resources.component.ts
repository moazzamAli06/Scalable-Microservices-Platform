import { Component } from '@angular/core';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-resources',
  standalone: true,
  imports: [ButtonComponent, TranslateModule],
  templateUrl: './resources.component.html',
  styleUrl: './resources.component.css',
})
export class ResourcesComponent {}
