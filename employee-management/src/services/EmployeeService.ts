import { Employee } from "../models/Employee";
import { LogMethod } from "../decorators/LogMethod";

export class EmployeeService {

    employees: Employee[] = [];

    @LogMethod
    addEmployee(employee: Employee): void {
        this.employees.push(employee);
        console.log("Employee Added Successfully");
    }

    @LogMethod
    updateSalary(employeeId: number, newSalary: number): void {

        const employee = this.employees.find(
            emp => emp.employeeId === employeeId
        );

        if (employee) {
            employee.salary = newSalary;
            console.log("Salary Updated Successfully");
        } else {
            console.log("Employee Not Found");
        }
    }

    displayEmployees(): void {
        console.log("\nEmployee List:");

        this.employees.forEach(employee => {
            employee.displayDetails();
        });
    }
}