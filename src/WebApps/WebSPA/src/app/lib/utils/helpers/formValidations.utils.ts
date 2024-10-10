import { FormGroup, ValidationErrors, ValidatorFn } from '@angular/forms';

function passwordValidator(): ValidatorFn {
  return (control): ValidationErrors | null => {
    if (!control.value) return null;

    const isValid =
      /[A-Z]/.test(control.value) &&
      /[0-9]/.test(control.value) &&
      /[!@#$%^&*(),.?":{}|<>]/.test(control.value) &&
      control.value.length >= 8;

    return isValid ? null : { passwordStrength: true };
  };
}

function urlValidator(): ValidatorFn {
  return (control): ValidationErrors | null => {
    if (!control.value) return null;
    let validUrl = true;

    try {
      new URL(control.value);
    } catch {
      validUrl = false;
    }

    return validUrl ? null : { invalidUrl: true };
  };
}

// Custom validator to check if password and confirm password match
function passwordMatchValidator(form: FormGroup): { missmatch: true } | null {
  return form.get('password')?.value === form.get('confirmPassword')?.value ? null : { missmatch: true };
}

export const formValidations = {
  passwordMatchValidator,
  passwordValidator,
  urlValidator,
};
