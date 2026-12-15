"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
class Department {
    constructor(departmentId, departmentName, employees = []) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
        this.employees = employees;
    }
    addEmployee(employeeName) {
        this.employees.push(employeeName);
        console.log(`${employeeName} added to ${this.departmentName}`);
    }
    displayDepartment() {
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Employees:", this.employees);
    }
}
exports.default = Department;
