import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-broadcast',
  standalone: true,
  imports: [CommonModule, InputComponent, ReactiveFormsModule, TranslateModule],
  templateUrl: './broadcast.component.html',
})
export class BroadcastComponent {
  broadcastForm: FormGroup;
  selectedUserTypes: string[] = ['Entrepreneurs', 'Investors'];
  selectedSubscription: string = 'Premium';
  selectedPlan: string = 'Advanced';
  mobileUserSelection: string = 'All';

  broadcastList = [
    {
      title: 'Big investment, big opportunities',
      message:
        'A cash bank deposit is the simplest, most easily understandable investment asset. A cash bank deposit is the simplest, most easily understandable.',
      date: '3 September',
      time: '03:21',
    },
    {
      title: 'Partners retreat 2024',
      message: 'A cash bank deposit is the simplest, most easily understandable investment asset.',
      date: '1 September',
      time: '03:21',
    },
  ];

  constructor(private _fb: FormBuilder) {
    this.broadcastForm = this._fb.group({
      title: ['', [Validators.required]],
      message: ['', [Validators.required]],
      entrepreneur: [false],
      advisor: [false],
      investor: [false],
      premium: [false],
      freemium: [false],
      starter: [false],
      advanced: [false],
      intensive: [false],
      mobileUser: ['null'],
      mobileYes: [false], // This tracks the Yes checkbox state
      mobileNo: [false], // This tracks the No checkbox state
    });
  }

  getSelectedUserTypes(): string {
    const types = [];
    if (this.broadcastForm.value.entrepreneur) types.push('Entrepreneurs');
    if (this.broadcastForm.value.advisor) types.push('Advisors');
    if (this.broadcastForm.value.investor) types.push('Investors');
    return types.length ? types.join(', ') : 'All';
  }

  getSelectedSubscription(): string {
    const subs = [];
    if (this.broadcastForm.value.premium) subs.push('Premium');
    if (this.broadcastForm.value.freemium) subs.push('Freemium');
    return subs.length ? subs.join(', ') : 'All';
  }

  getSelectedPlans(): string {
    const plans = [];
    if (this.broadcastForm.value.starter) plans.push('Starter');
    if (this.broadcastForm.value.advanced) plans.push('Advanced');
    if (this.broadcastForm.value.intensive) plans.push('Intensive');
    return plans.length ? plans.join(', ') : 'All';
  }
setMobileUser(selectedValue: 'desktop' | 'mobile' | 'both') {
  // Get current value from form
  const currentValue = this.broadcastForm.value.mobileUser;
  
  // If clicking the already selected option, deselect it
  // Otherwise select the new option
  const newValue = currentValue === selectedValue ? null : selectedValue;
  
  // Update form value
  this.broadcastForm.patchValue({
    mobileUser: newValue
  });
}
  removeUserType(type: string) {
    this.selectedUserTypes = this.selectedUserTypes.filter(t => t !== type);
  }

  removeSubscription() {
    this.selectedSubscription = '';
  }

  removePlan() {
    this.selectedPlan = '';
  }

  removeMobileUser() {
    this.mobileUserSelection = '';
  }
  
  onBroadcastSubmit(): void {
    if (this.broadcastForm.invalid) {
      this.broadcastForm.markAllAsTouched();
      return;
    }

    // Handle form submission here
    //console.log(this.broadcastForm.value);
  }
}
