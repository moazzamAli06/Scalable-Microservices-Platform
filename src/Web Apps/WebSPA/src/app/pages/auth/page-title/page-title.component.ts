import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-auth-page-title',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './page-title.component.html',
  styleUrls: ['./page-title.component.css'],
})
export class PageTitleComponent {
  @Input() title!: string;
  @Input() contentClass!: string;
  @Input() titleClass!: string;
}
