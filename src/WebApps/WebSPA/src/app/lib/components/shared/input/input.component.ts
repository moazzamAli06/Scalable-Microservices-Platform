import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output, Self, OnInit } from '@angular/core';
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
  // eslint-disable-next-line @angular-eslint/no-output-native
  @Output() blur: EventEmitter<void> = new EventEmitter<void>();
  @Input() placeholder?: string;

  value: string | undefined = ''; // To hold the input value locally
  disabled = false;

  onChange = (_value: string): void => {};
  onTouched = (): void => {};

  constructor(@Self() public controlDir: NgControl) {
    controlDir.valueAccessor = this;
  }

  ngOnInit(): void {
    this.class = this.readOnly ? ' bg-black/5 cursor-not-allowed ' : ' bg-white ';
  }

  writeValue(value: string): void {
    // Assign directly to the component's internal value without using setValue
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
    this.class = ' bg-black/5 cursor-not-allowed ';
  }

  // Method to handle input changes
  handleInputChange(event: Event): void {
    const inputValue = (event.target as HTMLInputElement).value;
    this.value = inputValue; // Update the internal value
    this.onChange(inputValue); // Notify Angular of the change
  }

  handleBlur(): void {
    this.onTouched();
    this.blur.emit();
  }
}
