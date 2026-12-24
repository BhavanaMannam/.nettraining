import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  duplicateSkillValidator,
  emailDomainValidator,
  minimumAgeValidator,
  nameValidator,
  passwordMatchValidator,
  passwordStrengthValidator,
  usernameValidator
} from '../../validators/custom-validators';
import { ApplicationService } from '../../services/application.service';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './job-application-form.html'
})
export class JobApplicationForm implements OnInit {
  private fb = inject(FormBuilder);
  private applicationService = inject(ApplicationService);

  applicationForm!: FormGroup;
  currentYear: number = new Date().getFullYear();
  submittedSuccessMessage: string = '';
  lastSubmittedId: string = '';
  rawSnapshotPreview: any = null;

  qualifications: string[] = ['B.Tech', 'B.E', 'B.Sc', 'BCA', 'MCA', 'M.Tech', 'MBA'];
  jobRoles: string[] = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];
  proficiencyLevels: string[] = ['Beginner', 'Intermediate', 'Advanced'];
  noticePeriods: string[] = ['Immediate', '15 Days', '30 Days', '60 Days', '90 Days'];

  ngOnInit(): void {
    this.buildForm();
    this.setupExperienceConditionalValidation();
  }

  private buildForm(): void {
    this.applicationForm = this.fb.group({
      personalInformation: this.fb.group({
        fullName: new FormControl('', [
          Validators.required,
          Validators.minLength(3),
          nameValidator()
        ]),
        email: new FormControl('', [
          Validators.required,
          Validators.email,
          emailDomainValidator(['gmail.com', 'outlook.com', 'yahoo.com'])
        ]),
        phoneNumber: new FormControl('', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/)
        ]),
        dateOfBirth: new FormControl('', [
          Validators.required,
          minimumAgeValidator(18)
        ]),
        gender: new FormControl('', [Validators.required]),
        address: new FormControl('', [
          Validators.required,
          Validators.minLength(10)
        ]),
        city: new FormControl('', [Validators.required]),
        pinCode: new FormControl('', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ])
      }),

      educationalInformation: this.fb.group({
        qualification: new FormControl('', [Validators.required]),
        specialization: new FormControl('', [Validators.required]),
        collegeName: new FormControl('', [Validators.required]),
        graduationYear: new FormControl<number | null>(null, [
          Validators.required,
          Validators.min(1980),
          Validators.max(this.currentYear)
        ]),
        percentage: new FormControl<number | null>(null, [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ])
      }),

      professionalInformation: this.fb.group({
        jobRole: new FormControl('', [Validators.required]),
        experienceType: new FormControl('Fresher', [Validators.required]),
        yearsOfExperience: new FormControl<number | null>(null),
        previousCompany: new FormControl(''),
        expectedSalary: new FormControl<number | null>(null, [
          Validators.required,
          Validators.min(15000)
        ]),
        preferredLocation: new FormControl('', [Validators.required]),
        noticePeriod: new FormControl('')
      }),

      skills: this.fb.array([this.createSkillGroup()], [duplicateSkillValidator()]),

      projects: this.fb.array([]),

      accountInformation: this.fb.group(
        {
          username: new FormControl('', [
            Validators.required,
            Validators.minLength(5),
            Validators.maxLength(20),
            usernameValidator()
          ]),
          password: new FormControl('', [
            Validators.required,
            Validators.minLength(6),
            passwordStrengthValidator()
          ]),
          confirmPassword: new FormControl('', [Validators.required]),
          termsAccepted: new FormControl(false, [Validators.requiredTrue])
        },
        { validators: passwordMatchValidator() }
      )
    });
  }

  // Task 5: Conditional Validation using valueChanges, setValidators, clearValidators, updateValueAndValidity
  private setupExperienceConditionalValidation(): void {
    const expTypeControl = this.professionalGroup.get('experienceType');
    const yearsControl = this.professionalGroup.get('yearsOfExperience');
    const companyControl = this.professionalGroup.get('previousCompany');
    const noticeControl = this.professionalGroup.get('noticePeriod');

    expTypeControl?.valueChanges.subscribe((type: string) => {
      if (type === 'Experienced') {
        yearsControl?.setValidators([Validators.required, Validators.min(1)]);
        companyControl?.setValidators([Validators.required, Validators.minLength(2)]);
        noticeControl?.setValidators([Validators.required]);
      } else {
        yearsControl?.clearValidators();
        companyControl?.clearValidators();
        noticeControl?.clearValidators();

        yearsControl?.setValue(null);
        companyControl?.setValue('');
        noticeControl?.setValue('');
      }
      yearsControl?.updateValueAndValidity();
      companyControl?.updateValueAndValidity();
      noticeControl?.updateValueAndValidity();
    });
  }

  // Nested FormGroup Getters
  get personalGroup(): FormGroup {
    return this.applicationForm.get('personalInformation') as FormGroup;
  }

  get educationalGroup(): FormGroup {
    return this.applicationForm.get('educationalInformation') as FormGroup;
  }

  get professionalGroup(): FormGroup {
    return this.applicationForm.get('professionalInformation') as FormGroup;
  }

  get accountGroup(): FormGroup {
    return this.applicationForm.get('accountInformation') as FormGroup;
  }

  get isExperienced(): boolean {
    return this.professionalGroup.get('experienceType')?.value === 'Experienced';
  }

  // FormArray Getters & Helpers (Task 4: push & removeAt)
  get skillsArray(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projectsArray(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  createSkillGroup(skillName = '', proficiencyLevel = 'Intermediate'): FormGroup {
    return this.fb.group({
      skillName: new FormControl(skillName, [Validators.required]),
      proficiencyLevel: new FormControl(proficiencyLevel, [Validators.required])
    });
  }

  addSkill(): void {
    if (this.skillsArray.length < 10) {
      this.skillsArray.push(this.createSkillGroup());
    }
  }

  removeSkill(index: number): void {
    if (this.skillsArray.length > 1) {
      this.skillsArray.removeAt(index);
    }
  }

  createProjectGroup(
    projectTitle = '',
    technologiesUsed = '',
    projectDescription = '',
    githubUrl = ''
  ): FormGroup {
    return this.fb.group({
      projectTitle: new FormControl(projectTitle, [Validators.required]),
      technologiesUsed: new FormControl(technologiesUsed, [Validators.required]),
      projectDescription: new FormControl(projectDescription, [
        Validators.required,
        Validators.minLength(20)
      ]),
      githubUrl: new FormControl(githubUrl, [
        Validators.pattern(/^https?:\/\/(www\.)?github\.com\/[A-Za-z0-9_.-]+(\/[A-Za-z0-9_.-]+)*\/?$/)
      ])
    });
  }

  addProject(): void {
    this.projectsArray.push(this.createProjectGroup());
  }

  removeProject(index: number): void {
    this.projectsArray.removeAt(index);
  }

  // Task 6: setValue() - Populate a complete sample application
  fillSampleWithSetValue(): void {
    // Adjust FormArrays to exact length required by setValue()
    while (this.skillsArray.length > 1) {
      this.skillsArray.removeAt(this.skillsArray.length - 1);
    }
    this.skillsArray.push(this.createSkillGroup());

    while (this.projectsArray.length > 0) {
      this.projectsArray.removeAt(this.projectsArray.length - 1);
    }
    this.projectsArray.push(this.createProjectGroup());

    this.applicationForm.setValue({
      personalInformation: {
        fullName: 'Mannam Bhavana',
        email: 'bhavana.mannam@gmail.com',
        phoneNumber: '9666037505',
        dateOfBirth: '2005-11-05',
        gender: 'Female',
        address: '12-45 Main Road, Phirangipuram',
        city: 'Guntur',
        pinCode: '522529'
      },
      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Artificial Intelligence & Data Science',
        collegeName: 'Seshadri Rao Gudlavalleru Engineering College',
        graduationYear: 2026,
        percentage: 88.8
      },
      professionalInformation: {
        jobRole: 'Full Stack Developer',
        experienceType: 'Experienced',
        yearsOfExperience: 1,
        previousCompany: 'Infosys Springboard',
        expectedSalary: 650000,
        preferredLocation: 'Hyderabad',
        noticePeriod: 'Immediate'
      },
      skills: [
        { skillName: 'Angular', proficiencyLevel: 'Advanced' },
        { skillName: 'Python', proficiencyLevel: 'Advanced' }
      ],
      projects: [
        {
          projectTitle: 'AI Smart Attendance System',
          technologiesUsed: 'Python, OpenCV, Angular, FastAPI',
          projectDescription:
            'Real-time multi-face recognition classroom attendance tracker with automated daily analytics.',
          githubUrl: 'https://github.com/BhavanaMannam/smart-attendance'
        }
      ],
      accountInformation: {
        username: 'bhavana_dev05',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        termsAccepted: true
      }
    });
  }

  // Task 6: patchValue() - Update selected personal information
  patchSelectedPersonalInfo(): void {
    this.applicationForm.patchValue({
      personalInformation: {
        city: 'Bengaluru',
        pinCode: '560001'
      },
      professionalInformation: {
        preferredLocation: 'Bengaluru'
      }
    });
  }

  // Task 6: reset() - Clear the application form
  resetApplicationForm(): void {
    while (this.skillsArray.length > 1) {
      this.skillsArray.removeAt(this.skillsArray.length - 1);
    }
    while (this.projectsArray.length > 0) {
      this.projectsArray.removeAt(this.projectsArray.length - 1);
    }

    this.applicationForm.reset({
      personalInformation: {
        fullName: '',
        email: '',
        phoneNumber: '',
        dateOfBirth: '',
        gender: '',
        address: '',
        city: '',
        pinCode: ''
      },
      educationalInformation: {
        qualification: '',
        specialization: '',
        collegeName: '',
        graduationYear: null,
        percentage: null
      },
      professionalInformation: {
        jobRole: '',
        experienceType: 'Fresher',
        yearsOfExperience: null,
        previousCompany: '',
        expectedSalary: null,
        preferredLocation: '',
        noticePeriod: ''
      },
      skills: [{ skillName: '', proficiencyLevel: 'Intermediate' }],
      accountInformation: {
        username: '',
        password: '',
        confirmPassword: '',
        termsAccepted: false
      }
    });
    this.rawSnapshotPreview = null;
  }

  // Task 6: getRawValue() & markAllAsTouched()
  onSubmit(): void {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const rawValues = this.applicationForm.getRawValue();
    this.rawSnapshotPreview = {
      applicant: rawValues.personalInformation.fullName,
      role: rawValues.professionalInformation.jobRole,
      skillsCount: rawValues.skills.length,
      projectsCount: rawValues.projects.length
    };

    const saved = this.applicationService.addApplication(rawValues);
    this.lastSubmittedId = saved.id;
    this.submittedSuccessMessage = `Application (${saved.id}) submitted successfully for ${saved.personalInformation.fullName}!`;
    this.resetApplicationForm();
  }

  // Helper for Bootstrap is-invalid / is-valid classes
  isInvalid(control: AbstractControl | null): boolean {
    return Boolean(control && control.invalid && (control.dirty || control.touched));
  }

  isValid(control: AbstractControl | null): boolean {
    return Boolean(control && control.valid && (control.dirty || control.touched));
  }
}
