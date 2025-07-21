import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NewAssignedUserComponent } from './new-assigned-user.component';

describe('NewAssignedUserComponent', () => {
  let component: NewAssignedUserComponent;
  let fixture: ComponentFixture<NewAssignedUserComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NewAssignedUserComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(NewAssignedUserComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
