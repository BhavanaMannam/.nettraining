"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const Employee_1 = require("./models/Employee");
const Department_1 = __importDefault(require("./models/Department"));
const Manager_1 = require("./models/Manager");
const EmployeeService_1 = require("./services/EmployeeService");
// Primitive types
let companyName = "Tech Solutions";
let totalEmployees = 3;
let isCompanyActive = true;
// Array
let employeeNames = ["Bhavana", "Rahul", "Priya"];
// Object type
let employeeInfo = {
    id: 101,
    name: "Bhavana"
};
// Function parameter and return types
function calculateBonus(salary) {
    return salary * 0.10;
}
console.log("\n--- Company Information ---");
console.log(companyName, totalEmployees, isCompanyActive);
console.log(employeeNames);
console.log(employeeInfo);
const address = {
    city: "Gudivada",
    state: "Andhra Pradesh"
};
console.log("Address:", address);
const details = {
    id: 101,
    name: "Bhavana",
    email: "bhavana@gmail.com",
    status: "Active"
};
console.log("Employee Details:", details);
// Create Employee objects
console.log("\n--- Employee Management ---");
const employee1 = new Employee_1.Employee(101, "Bhavana", "bhavana@gmail.com", 30000, true);
const employee2 = new Employee_1.Employee(102, "Rahul", "rahul@gmail.com", 35000, true);
// Employee service
const service = new EmployeeService_1.EmployeeService();
service.addEmployee(employee1);
service.addEmployee(employee2);
service.updateSalary(101, 40000);
service.displayEmployees();
// Department management
console.log("\n--- Department Management ---");
const department = new Department_1.default(1, "Development");
department.addEmployee("Bhavana");
department.addEmployee("Rahul");
department.displayDepartment();
// Manager management
console.log("\n--- Manager Details ---");
const manager = new Manager_1.Manager(1, "Arun", "Development");
manager.displayManager();
// Function execution
console.log("\n--- Bonus Calculation ---");
console.log("Bonus:", calculateBonus(employee1.salary));
