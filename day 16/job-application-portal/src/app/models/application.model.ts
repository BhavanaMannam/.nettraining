export interface PersonalInformation {
  fullName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  address: string;
  city: string;
  pinCode: string;
}

export interface EducationalInformation {
  qualification: string;
  specialization: string;
  collegeName: string;
  graduationYear: number;
  percentage: number;
}

export interface ProfessionalInformation {
  jobRole: string;
  experienceType: 'Fresher' | 'Experienced';
  yearsOfExperience: number | null;
  previousCompany: string;
  expectedSalary: number;
  preferredLocation: string;
  noticePeriod: string;
}

export interface AccountSummary {
  username: string;
  termsAccepted: boolean;
}

export interface SkillItem {
  skillName: string;
  proficiencyLevel: 'Beginner' | 'Intermediate' | 'Advanced';
}

export interface ProjectItem {
  projectTitle: string;
  technologiesUsed: string;
  projectDescription: string;
  githubUrl: string;
}

export interface JobApplication {
  id: string;
  submittedAt: string;
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  accountInformation: AccountSummary;
  skills: SkillItem[];
  projects: ProjectItem[];
}
