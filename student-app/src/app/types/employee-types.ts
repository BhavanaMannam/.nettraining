import { AddressType } from "./address-types";
import { CompanyType } from "./company-types";

export interface EmployeeType {
  empId: number;
  name: string;
  salary: number;
  address: AddressType,
  workExperience: number,
  companyDetails: CompanyType
}
