import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, OnInit, Output, Self } from '@angular/core';
import { AbstractControl, ControlValueAccessor, FormsModule, NgControl } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-input',
  standalone: true,
  imports: [CommonModule, TranslateModule, FormsModule],
  templateUrl: './input.component.html',
  styleUrls: ['./input.component.css'],
})
export class InputComponent implements ControlValueAccessor, OnInit {
  @Input() control?: AbstractControl | null = null;
  @Input() type = 'text';
  @Input() readOnly = false;
  @Input() class = '';
  @Input() label = '';
  @Input() name = '';
  @Input() rows = 4;
  @Input() placeholder?: string;

  value: string | undefined = '';
  disabled = false; // Reflect form control's disabled state

  @Output() blur: EventEmitter<void> = new EventEmitter<void>();

  onChange = (_value: string): void => {};
  onTouched = (): void => {};

  constructor(@Self() public controlDir: NgControl) {
    controlDir.valueAccessor = this;
  }

  ngOnInit(): void {
    if (!this.class) {
      this.class = this.readOnly ? ' bg-disabledBackground cursor-not-allowed ' : ' bg-white ';
    }
    this.disabled = this.controlDir.control?.disabled || false;
    //console.log(`InputComponent: ngOnInit for name=${this.name}, disabled=${this.disabled}`); // Debug log
  }

  writeValue(value: string): void {
    this.value = value;
  }

  registerOnChange(onChange: (value: string) => void): void {
    this.onChange = onChange;
  }

  registerOnTouched(onTouched: () => void): void {
    this.onTouched = onTouched;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
    //console.log(`InputComponent: setDisabledState called, disabled=${this.disabled} for name=${this.name}`); // Debug log
  }

  handleInputChange(event: Event): void {
    if (this.disabled) {
      //console.log(`InputComponent: Input change ignored due to disabled state for name=${this.name}`); // Debug log
      return;
    }
    const inputValue = (event.target as HTMLInputElement | HTMLTextAreaElement).value;
    this.value = inputValue;
    this.onChange(inputValue);
  }

  handleBlur(): void {
    this.onTouched();
    this.blur.emit();
  }
}