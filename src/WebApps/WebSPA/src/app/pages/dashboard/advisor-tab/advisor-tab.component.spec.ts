import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdvisorTabComponent } from './advisor-tab.component';

describe('AdvisorTabComponent', () => {
  let component: AdvisorTabComponent;
  let fixture: ComponentFixture<AdvisorTabComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdvisorTabComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AdvisorTabComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
