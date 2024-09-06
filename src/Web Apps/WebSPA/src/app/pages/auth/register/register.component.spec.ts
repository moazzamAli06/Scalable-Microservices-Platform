import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { InputComponent } from '@lib/components/shared/input/input.component';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { PageTitleComponent } from '../page-title/page-title.component';
import { RegisterComponent } from './register.component';

describe('RegisterComponent', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;
  let mockRouter: any;

  beforeEach(async () => {
    mockRouter = { navigate: jasmine.createSpy('navigate') };

    await TestBed.configureTestingModule({
      imports: [
        ReactiveFormsModule,
        TranslateModule.forRoot(),
        HeaderComponent,
        PageTitleComponent,
        ButtonComponent,
        InputComponent,
      ],
      declarations: [RegisterComponent],
      providers: [FormBuilder, { provide: Router, useValue: mockRouter }],
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize the form with default values', () => {
    const signupForm = component.signupForm;
    const signupFormValues = {
      name: '',
      company: '',
      email: '',
      password: '',
      confirmPassword: '',
      terms: false,
    };
    expect(signupForm.value).toEqual(signupFormValues);
  });

  it('should toggle password visibility', () => {
    expect(component.hidePassword).toBeTrue();
    component.togglePasswordVisibility();
    expect(component.hidePassword).toBeFalse();
    component.togglePasswordVisibility();
    expect(component.hidePassword).toBeTrue();
  });

  it('should toggle confirm password visibility', () => {
    expect(component.hideConfirmPassword).toBeTrue();
    component.toggleConfirmPasswordVisibility();
    expect(component.hideConfirmPassword).toBeFalse();
    component.toggleConfirmPasswordVisibility();
    expect(component.hideConfirmPassword).toBeTrue();
  });

  it('should mark all fields as touched and not navigate if form is invalid', () => {
    spyOn(component.signupForm, 'markAllAsTouched');
    component.onSubmit();
    expect(component.signupForm.markAllAsTouched).toHaveBeenCalled();
    expect(mockRouter.navigate).not.toHaveBeenCalled();
  });

  it('should navigate to /auth/interests on valid form submission', () => {
    component.signupForm.setValue({
      name: 'John Doe',
      company: 'Company',
      email: 'johndoe@example.com',
      password: 'Password123!',
      confirmPassword: 'Password123!',
      terms: true,
    });
    component.onSubmit();
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/auth/interests']);
  });
});
