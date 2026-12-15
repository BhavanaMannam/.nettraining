export default class Department {

    departmentId: number;
    departmentName: string;
    employees: string[];

    constructor(
        departmentId: number,
        departmentName: string,
        employees: string[] = []
    ) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
        this.employees = employees;
    }

    addEmployee(employeeName: string): void {
        this.employees.push(employeeName);
        console.log(`${employeeName} added to ${this.departmentName}`);
    }

    displayDepartment(): void {
        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Employees:", this.employees);
    }
}