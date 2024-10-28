import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Interest } from '@lib/interfaces';

@Component({
  selector: 'app-interests',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './interests.component.html',
  styleUrls: ['./interests.component.css'],
})
export class InterestsComponent {
  @Input() interest: Interest = { id: '', title: '', imageUrl: '' };
  @Output() selectedInterestsEmitter: EventEmitter<string[]> = new EventEmitter<string[]>();
  @Input() selectedInterestIds: string[] = [];

  isSelected(interest: Interest): boolean {
    return this.selectedInterestIds && this.selectedInterestIds.length > 0 ? this.selectedInterestIds.findIndex(x => x === interest.id) > -1: false;
  }

  toggleSelection(interest: Interest): void {
    const index =this.selectedInterestIds && this.selectedInterestIds.length > 0 ?  this.selectedInterestIds.findIndex(x => x === interest.id) : -1;
    if (index === -1) {
      this.selectedInterestIds.push(interest.id);
    } else {
      this.selectedInterestIds.splice(index, 1);
    }
    this.selectedInterestsEmitter.emit(this.selectedInterestIds);
  }
}
