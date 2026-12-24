import { AbstractControl, FormArray, ValidationErrors, ValidatorFn } from '@angular/forms';

// 1. Name Validator
export function nameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value) {
      return null;
    }
    const str = String(value);
    const onlyAlphaAndSpaces = /^[A-Za-z ]+$/.test(str);
    const hasLetter = /[A-Za-z]/.test(str);

    if (!onlyAlphaAndSpaces || !hasLetter) {
      return {
        invalidName: 'Name must contain only alphabetic characters and spaces.'
      };
    }
    return null;
  };
}

// 2. Email Domain Validator (Parameterized)
export function emailDomainValidator(allowedDomains: string[]): ValidatorFn {
  const normalized = allowedDomains.map(d => d.toLowerCase());
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value || typeof value !== 'string' || !value.includes('@')) {
      return null;
    }
    const domain = value.split('@')[1]?.toLowerCase().trim();
    if (!domain || !normalized.includes(domain)) {
      return {
        invalidEmailDomain: 'Please enter an email with an allowed domain.'
      };
    }
    return null;
  };
}

// 3. Password Strength Validator (Individual error flags for each requirement)
export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value || typeof value !== 'string') {
      return null;
    }

    const errors: ValidationErrors = {};

    if (value.length < 6) {
      errors['minChars'] = 'Password must be at least 6 characters long.';
    }
    if (!/[A-Z]/.test(value)) {
      errors['uppercase'] = 'Password must contain at least one uppercase letter.';
    }
    if (!/[a-z]/.test(value)) {
      errors['lowercase'] = 'Password must contain at least one lowercase letter.';
    }
    if (!/[0-9]/.test(value)) {
      errors['number'] = 'Password must contain at least one number.';
    }
    if (!/[^A-Za-z0-9\s]/.test(value)) {
      errors['specialChar'] = 'Password must contain at least one special character.';
    }
    if (/\s/.test(value)) {
      errors['whitespace'] = 'Password must not contain any whitespace.';
    }

    return Object.keys(errors).length > 0 ? errors : null;
  };
}

// 4. Confirm Password Validator (FormGroup-level cross-field validator)
export function passwordMatchValidator(): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;

    if (!password || !confirmPassword) {
      return null;
    }

    if (password !== confirmPassword) {
      return {
        passwordMismatch: 'Password and Confirm Password do not match.'
      };
    }
    return null;
  };
}

// 5. Minimum Age Validator (Parameterized)
export function minimumAgeValidator(minAge: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value) {
      return null;
    }

    const dob = new Date(value);
    const today = new Date();
    today.setHours(0, 0, 0, 0);

    if (isNaN(dob.getTime()) || dob > today) {
      return {
        minimumAge: 'Applicant must be at least 18 years old.'
      };
    }

    let age = today.getFullYear() - dob.getFullYear();
    const monthDiff = today.getMonth() - dob.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < dob.getDate())) {
      age--;
    }

    if (age < minAge) {
      return {
        minimumAge: `Applicant must be at least ${minAge} years old.`
      };
    }
    return null;
  };
}

// 6. Username Validator
export function usernameValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value = control.value;
    if (!value || typeof value !== 'string') {
      return null;
    }
    const isValid = /^[A-Za-z][A-Za-z0-9_]*$/.test(value);
    if (!isValid) {
      return {
        invalidUsername:
          'Username must start with a letter and contain only letters, numbers, and underscores (no spaces).'
      };
    }
    return null;
  };
}

// Bonus Helper: Duplicate Skill Validator on FormArray
export function duplicateSkillValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    if (!(control instanceof FormArray)) {
      return null;
    }
    const seen = new Set<string>();
    for (const group of control.controls) {
      const rawName = group.get('skillName')?.value;
      if (rawName && typeof rawName === 'string') {
        const normalized = rawName.trim().toLowerCase();
        if (normalized && seen.has(normalized)) {
          return {
            duplicateSkill: `Duplicate skill "${rawName.trim()}" is not allowed.`
          };
        }
        seen.add(normalized);
      }
    }
    return null;
  };
}
