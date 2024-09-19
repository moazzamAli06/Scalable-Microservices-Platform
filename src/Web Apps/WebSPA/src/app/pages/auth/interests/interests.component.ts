import { CommonModule } from '@angular/common';
import { Component, Input } from '@angular/core';
import { FormArray, FormBuilder, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { Interest } from '@lib/interfaces';
import { AuthService } from '@lib/services';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';
import { storage } from '@lib/utils';

@Component({
  selector: 'app-interests',
  standalone: true,
  imports: [CommonModule, TranslateModule, HeaderComponent, ReactiveFormsModule, PageTitleComponent, ButtonComponent],
  templateUrl: './interests.component.html',
  styleUrls: ['./interests.component.css'],
})
export class InterestsComponent {
  @Input() title: boolean = true;
  @Input() action: boolean = true;
  interests: Interest[] = [];
  selectedInterestIds: Set<string> = new Set<string>();
  interestsForm: FormGroup;
  constructor(private fb: FormBuilder, private _authService: AuthService, private _router: Router) {
    this.interestsForm = this.fb.group({
      selectedInterests: this.fb.array([]),
    });
  }

  ngOnInit(): void {
    this._authService.getInterests().subscribe(response => {
      if (response.data.length > 0) {
        this.interests = response.data.map(interest => {
          return { ...interest, imageUrl: 'https://picsum.photos/170' };
        });
      }
    });
  }

  get selectedInterests(): FormArray {
    return this.interestsForm.get('selectedInterests') as FormArray;
  }

  toggleSelection(interest: Interest): void {
    const index = this.selectedInterests.controls.findIndex(x => x.value === interest.title);
    if (index === -1) {
      this.selectedInterests.push(new FormControl(interest.title));
      this.selectedInterestIds.add(interest.id);
    } else {
      this.selectedInterests.removeAt(index);
      this.selectedInterestIds.delete(interest.id);
    }
  }

  isSelected(interest: Interest): boolean {
    return this.selectedInterestIds.has(interest.id);
  }

  onSubmit(): void {
    const decodedToken = storage.decodeToken(storage.getItem('appSession')?.accessToken as string);
    const sid = decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid'];
    this._authService.saveUserInterests(sid, Array.from(this.selectedInterestIds)).subscribe(response => {
      if (response) {
        this._authService.isAuthenticated$.next(true);
        this._router.navigate(['/']);
      }
    });
  }

  onSkip(): void {
    this._authService.isAuthenticated$.next(true);
    this._router.navigate(['/']);
  }
}
