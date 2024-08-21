import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';
import { HeaderComponent } from '../header/header.component';
import { RegisterComponent } from './register.component';

describe('RegisterComponent', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, TranslateModule.forRoot(), HeaderComponent],
      declarations: [RegisterComponent],
      providers: [FormBuilder],
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize form with default values', () => {
    expect(component.signupForm).toBeDefined();
    expect(component.signupForm.controls['name'].value).toBe('');
    expect(component.signupForm.controls['company'].value).toBe('');
    expect(component.signupForm.controls['email'].value).toBe('');
    expect(component.signupForm.controls['password'].value).toBe('');
    expect(component.signupForm.controls['confirmPassword'].value).toBe('');
    expect(component.signupForm.controls['terms'].value).toBe(false);
  });

  it('should validate password strength', () => {
    const passwordControl = component.signupForm.controls['password'];

    // Test invalid password
    passwordControl.setValue('abc');
    expect(passwordControl.errors).toEqual({ passwordStrength: true });

    // Test valid password
    passwordControl.setValue('Valid1@Password');
    expect(passwordControl.errors).toBeNull();
  });

  it('should toggle password visibility', () => {
    component.togglePasswordVisibility();
    expect(component.hidePassword).toBeFalse();

    component.togglePasswordVisibility();
    expect(component.hidePassword).toBeTrue();
  });

  it('should toggle confirm password visibility', () => {
    component.toggleConfirmPasswordVisibility();
    expect(component.hideConfirmPassword).toBeFalse();

    component.toggleConfirmPasswordVisibility();
    expect(component.hideConfirmPassword).toBeTrue();
  });

  it('should validate if password and confirm password match', () => {
    const form = component.signupForm;
    form.controls['password'].setValue('Valid1@Password');
    form.controls['confirmPassword'].setValue('Valid1@Password');
    form.updateValueAndValidity();

    expect(form.errors).toBeNull();

    form.controls['confirmPassword'].setValue('DifferentPassword');
    form.updateValueAndValidity();

    expect(form.errors).toEqual({ missmatch: true });
  });

  it('should mark all controls as touched on submit if the form is invalid', () => {
    spyOn(component.signupForm, 'markAllAsTouched');
    component.onSubmit();
    expect(component.signupForm.markAllAsTouched).toHaveBeenCalled();
  });

  it('should not mark controls as touched on submit if the form is valid', () => {
    component.signupForm.controls['name'].setValue('Test Name');
    component.signupForm.controls['email'].setValue('test@example.com');
    component.signupForm.controls['password'].setValue('Valid1@Password');
    component.signupForm.controls['confirmPassword'].setValue('Valid1@Password');
    component.signupForm.controls['terms'].setValue(true);

    spyOn(component.signupForm, 'markAllAsTouched');
    component.onSubmit();
    expect(component.signupForm.markAllAsTouched).not.toHaveBeenCalled();
  });
});
