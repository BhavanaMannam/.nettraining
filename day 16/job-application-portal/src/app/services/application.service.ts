import { Injectable } from '@angular/core';
import { JobApplication } from '../models/application.model';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {
  private applications: JobApplication[] = [
    {
      id: 'APP-2026-101',
      submittedAt: '2026-12-20T10:30:00.000Z',
      personalInformation: {
        fullName: 'Ananya Reddy',
        email: 'ananya.reddy@gmail.com',
        phoneNumber: '9876543210',
        dateOfBirth: '2002-05-14',
        gender: 'Female',
        address: '42 Green Park Colony, Benz Circle',
        city: 'Vijayawada',
        pinCode: '520010'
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
        experienceType: 'Fresher',
        yearsOfExperience: null,
        previousCompany: '',
        expectedSalary: 550000,
        preferredLocation: 'Hyderabad',
        noticePeriod: ''
      },
      accountInformation: {
        username: 'ananya_dev',
        termsAccepted: true
      },
      skills: [
        { skillName: 'Angular', proficiencyLevel: 'Advanced' },
        { skillName: 'TypeScript', proficiencyLevel: 'Advanced' },
        { skillName: 'Python', proficiencyLevel: 'Intermediate' }
      ],
      projects: [
        {
          projectTitle: 'AI Food Redistribution System',
          technologiesUsed: 'React, FastAPI, MongoDB, Tailwind CSS',
          projectDescription:
            'Full-stack surplus food management platform connecting donors and shelters with real-time barcode tracking.',
          githubUrl: 'https://github.com/example/food-redistribution'
        }
      ]
    },
    {
      id: 'APP-2026-102',
      submittedAt: '2026-12-21T09:15:00.000Z',
      personalInformation: {
        fullName: 'Karthik Varma',
        email: 'karthik.varma@outlook.com',
        phoneNumber: '9123456789',
        dateOfBirth: '1999-09-22',
        gender: 'Male',
        address: '18 Madhapur Hi-Tech City Road',
        city: 'Hyderabad',
        pinCode: '500081'
      },
      educationalInformation: {
        qualification: 'MCA',
        specialization: 'Computer Applications',
        collegeName: 'Osmania University',
        graduationYear: 2023,
        percentage: 84.5
      },
      professionalInformation: {
        jobRole: 'Backend Developer',
        experienceType: 'Experienced',
        yearsOfExperience: 3,
        previousCompany: 'Infosys Limited',
        expectedSalary: 950000,
        preferredLocation: 'Bengaluru',
        noticePeriod: '30 Days'
      },
      accountInformation: {
        username: 'karthik_99',
        termsAccepted: true
      },
      skills: [
        { skillName: 'Node.js', proficiencyLevel: 'Advanced' },
        { skillName: 'PostgreSQL', proficiencyLevel: 'Intermediate' }
      ],
      projects: [
        {
          projectTitle: 'Distributed Payment Gateway',
          technologiesUsed: 'Node.js, Express, Redis, Docker',
          projectDescription:
            'High-throughput microservice architecture handling idempotent payment transactions and webhook retries.',
          githubUrl: 'https://github.com/example/payment-gateway'
        }
      ]
    }
  ];

  private counter = 103;

  addApplication(rawFormValue: any): JobApplication {
    const id = `APP-2026-${this.counter++}`;

    // Explicitly exclude password and confirmPassword from stored data
    const sanitizedApplication: JobApplication = {
      id,
      submittedAt: new Date().toISOString(),
      personalInformation: {
        fullName: rawFormValue.personalInformation.fullName.trim(),
        email: rawFormValue.personalInformation.email.trim(),
        phoneNumber: rawFormValue.personalInformation.phoneNumber.trim(),
        dateOfBirth: rawFormValue.personalInformation.dateOfBirth,
        gender: rawFormValue.personalInformation.gender,
        address: rawFormValue.personalInformation.address.trim(),
        city: rawFormValue.personalInformation.city.trim(),
        pinCode: rawFormValue.personalInformation.pinCode.trim()
      },
      educationalInformation: {
        qualification: rawFormValue.educationalInformation.qualification,
        specialization: rawFormValue.educationalInformation.specialization.trim(),
        collegeName: rawFormValue.educationalInformation.collegeName.trim(),
        graduationYear: Number(rawFormValue.educationalInformation.graduationYear),
        percentage: Number(rawFormValue.educationalInformation.percentage)
      },
      professionalInformation: {
        jobRole: rawFormValue.professionalInformation.jobRole,
        experienceType: rawFormValue.professionalInformation.experienceType,
        yearsOfExperience:
          rawFormValue.professionalInformation.experienceType === 'Experienced'
            ? Number(rawFormValue.professionalInformation.yearsOfExperience)
            : null,
        previousCompany:
          rawFormValue.professionalInformation.experienceType === 'Experienced'
            ? rawFormValue.professionalInformation.previousCompany.trim()
            : '',
        expectedSalary: Number(rawFormValue.professionalInformation.expectedSalary),
        preferredLocation: rawFormValue.professionalInformation.preferredLocation.trim(),
        noticePeriod:
          rawFormValue.professionalInformation.experienceType === 'Experienced'
            ? rawFormValue.professionalInformation.noticePeriod
            : ''
      },
      accountInformation: {
        username: rawFormValue.accountInformation.username.trim(),
        termsAccepted: Boolean(rawFormValue.accountInformation.termsAccepted)
      },
      skills: (rawFormValue.skills || []).map((s: any) => ({
        skillName: s.skillName.trim(),
        proficiencyLevel: s.proficiencyLevel
      })),
      projects: (rawFormValue.projects || []).map((p: any) => ({
        projectTitle: p.projectTitle.trim(),
        technologiesUsed: p.technologiesUsed.trim(),
        projectDescription: p.projectDescription.trim(),
        githubUrl: (p.githubUrl || '').trim()
      }))
    };

    this.applications = [sanitizedApplication, ...this.applications];
    return sanitizedApplication;
  }

  getAllApplications(): JobApplication[] {
    return this.applications;
  }

  getApplicationById(id: string): JobApplication | undefined {
    return this.applications.find(app => app.id === id);
  }

  deleteApplication(id: string): void {
    this.applications = this.applications.filter(app => app.id !== id);
  }
}
