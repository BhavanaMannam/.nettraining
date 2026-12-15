import { Employee } from "./models/Employee";
import Department from "./models/Department";
import { Manager } from "./models/Manager";
import { EmployeeService } from "./services/EmployeeService";

// Primitive types
let companyName: string = "Tech Solutions";
let totalEmployees: number = 3;
let isCompanyActive: boolean = true;

// Array
let employeeNames: string[] = ["Bhavana", "Rahul", "Priya"];

// Object type
let employeeInfo: { id: number; name: string } = {
    id: 101,
    name: "Bhavana"
};

// Interface
interface Address {
    city: string;
    state: string;
}

// Type alias
type EmployeeStatus = "Active" | "Inactive";

// Union type and optional property
type EmployeeDetails = {
    id: number | string;
    name: string;
    email?: string;
    status: EmployeeStatus;
};

// Function parameter and return types
function calculateBonus(salary: number): number {
    return salary * 0.10;
}

console.log("\n--- Company Information ---");
console.log(companyName, totalEmployees, isCompanyActive);
console.log(employeeNames);
console.log(employeeInfo);

const address: Address = {
    city: "Gudivada",
    state: "Andhra Pradesh"
};

console.log("Address:", address);

const details: EmployeeDetails = {
    id: 101,
    name: "Bhavana",
    email: "bhavana@gmail.com",
    status: "Active"
};

console.log("Employee Details:", details);

// Create Employee objects
console.log("\n--- Employee Management ---");

const employee1 = new Employee(
    101,
    "Bhavana",
    "bhavana@gmail.com",
    30000,
    true
);

const employee2 = new Employee(
    102,
    "Rahul",
    "rahul@gmail.com",
    35000,
    true
);

// Employee service
const service = new EmployeeService();

service.addEmployee(employee1);
service.addEmployee(employee2);

service.updateSalary(101, 40000);
service.displayEmployees();

// Department management
console.log("\n--- Department Management ---");

const department = new Department(1, "Development");

department.addEmployee("Bhavana");
department.addEmployee("Rahul");
department.displayDepartment();

// Manager management
console.log("\n--- Manager Details ---");

const manager = new Manager(1, "Arun", "Development");

manager.displayManager();

// Function execution
console.log("\n--- Bonus Calculation ---");
console.log("Bonus:", calculateBonus(employee1.salary));