import { CommonModule } from '@angular/common';
import { Component, ElementRef, EventEmitter, HostListener, Input, OnInit, Output } from '@angular/core';
import { FieldsVisibility, SensitiveProfileFields } from '@lib/enums/fields-visibility.enum';
import { TranslateModule, TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-view-toggle',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './view-toggle.component.html',
  styleUrls: ['./view-toggle.component.css'],
})
export class ViewToggleComponent implements OnInit {
  @Input() selectedOption!: number;
  @Output() optionSelected = new EventEmitter<{ option: number; for: number }>();
  @Input() class = '';
  @Input() for!: number;
  @Input() dropdownClass = '';
  dropdownOpen = false;
  fieldsVisibility = FieldsVisibility;
  constructor(private eRef: ElementRef, private translate: TranslateService) {}
  ngOnInit(): void {
    this.class = this.for === SensitiveProfileFields.Email ? ' bg-transparent ' : ' bg-white ';
  }
  options = [
    { value: FieldsVisibility.OnlyMe, label: this.translate.instant('common.onlyYou'), icon: 'lock' },
    {
      value: FieldsVisibility.OnlyConnects,
      label: this.translate.instant('common.yourConnections'),
      icon: 'group',
    },
    {
      value: FieldsVisibility.Anyone,
      label: this.translate.instant('common.anyone'),
      icon: 'globe',
    },
  ];

  selectOption(option: number): void {
    this.selectedOption = option;
    this.optionSelected.emit({ option: option, for: this.for });
    this.dropdownOpen = false; // Close the dropdown after selection
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event): void {
    if (this.dropdownOpen && !this.eRef.nativeElement.contains(event.target)) {
      this.dropdownOpen = false;
    }
  }

  @HostListener('document:keydown.escape', ['$event'])
  onEscapePress(event: KeyboardEvent): void {
    this.dropdownOpen = false;
  }
}
