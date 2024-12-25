import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HoldingCompanyComponent } from './holding-company.component';

describe('HoldingCompanyComponent', () => {
  let component: HoldingCompanyComponent;
  let fixture: ComponentFixture<HoldingCompanyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HoldingCompanyComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(HoldingCompanyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
