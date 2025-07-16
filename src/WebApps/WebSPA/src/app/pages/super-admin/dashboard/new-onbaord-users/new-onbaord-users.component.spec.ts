import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NewOnbaordUsersComponent } from './new-onbaord-users.component';

describe('NewOnbaordUsersComponent', () => {
  let component: NewOnbaordUsersComponent;
  let fixture: ComponentFixture<NewOnbaordUsersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NewOnbaordUsersComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(NewOnbaordUsersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
