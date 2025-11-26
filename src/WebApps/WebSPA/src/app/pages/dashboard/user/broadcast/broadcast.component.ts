import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { TranslateModule } from '@ngx-translate/core';
@Component({
  selector: 'app-broadcast',
  standalone: true,
  imports: [ CommonModule, InputComponent, ReactiveFormsModule, TranslateModule],
  templateUrl: './broadcast.component.html',
})
export class BroadcastComponent {
  broadcastForm: FormGroup;
  companyName = 'Decro';
  broadcastList = [
    {
      title: 'Big investment, big opportunities',
      message:
        'A cash bank deposit is the simplest, most easily understandable investment asset. A cash bank deposit is the simplest, most easily understandable.',
      date: '3 September',
      time: '03:21'
    },
    {
      title: 'Market Update',
      message:
        'Stocks rallied strongly today amid optimism over economic data. Investors are encouraged by signs of growth.',
      date: '5 September',
      time: '14:45'
    },
    {
      title: 'Market Update',
      message:
        'Stocks rallied strongly today amid optimism over economic data. Investors are encouraged by signs of growth.',
      date: '5 September',
      time: '14:45'
    },
    {
      title: 'Market Update',
      message:
        'Stocks rallied strongly today amid optimism over economic data. Investors are encouraged by signs of growth.',
      date: '5 September',
      time: '14:45'
    }
  ];
 constructor(private _fb: FormBuilder) {
    this.broadcastForm = this._fb.group({
      title: ['', [Validators.required]],
      message: ['', [Validators.required]],
    });
  }

  onBroadcastSubmit(): void {
    if (this.broadcastForm.invalid) {
      this.broadcastForm.markAllAsTouched();
      return;
    }
    
    // Handle form submission here
   // console.log(this.broadcastForm.value);
  }
}
