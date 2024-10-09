import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RouterTestingModule } from '@angular/router/testing';
import { BusinessCompanyComponent } from './business-company.component';

describe('BusinessCompanyComponent', () => {
  let component: BusinessCompanyComponent;
  let fixture: ComponentFixture<BusinessCompanyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BusinessCompanyComponent, RouterTestingModule],
    }).compileComponents();

    fixture = TestBed.createComponent(BusinessCompanyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
