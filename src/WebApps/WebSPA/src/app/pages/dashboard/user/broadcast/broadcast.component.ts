import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';

@Component({
  selector: 'app-broadcast',
  standalone: true,
  imports: [ CommonModule],
  templateUrl: './broadcast.component.html',
  styles: ``
})
export class BroadcastComponent {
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
    }
  ];
}
