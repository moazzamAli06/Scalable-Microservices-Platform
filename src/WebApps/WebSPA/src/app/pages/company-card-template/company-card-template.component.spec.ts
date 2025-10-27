import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyCardTemplateComponent } from './company-card-template.component';

describe('CompanyCardTemplateComponent', () => {
  let component: CompanyCardTemplateComponent;
  let fixture: ComponentFixture<CompanyCardTemplateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompanyCardTemplateComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CompanyCardTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
