import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimRequestDialogComponent } from './claim-request-dialog.component';

describe('ClaimRequestDialogComponent', () => {
  let component: ClaimRequestDialogComponent;
  let fixture: ComponentFixture<ClaimRequestDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClaimRequestDialogComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ClaimRequestDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
