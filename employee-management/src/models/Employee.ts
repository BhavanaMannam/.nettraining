import { LogClass } from "../decorators/LogClass";
import { Required } from "../decorators/Required";

@LogClass
export class Employee {

    @Required
    employeeId: number;

    @Required
    employeeName: string;

    @Required
    email: string;

    salary: number;
    isActive: boolean;

    constructor(
        employeeId: number,
        employeeName: string,
        email: string,
        salary: number,
        isActive: boolean
    ) {
        this.employeeId = employeeId;
        this.employeeName = employeeName;
        this.email = email;
        this.salary = salary;
        this.isActive = isActive;
    }

    displayDetails(): void {
        console.log("Employee ID:", this.employeeId);
        console.log("Employee Name:", this.employeeName);
        console.log("Email:", this.email);
        console.log("Salary:", this.salary);
        console.log("Active:", this.isActive);
    }
}