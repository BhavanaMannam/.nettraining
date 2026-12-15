"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Manager = void 0;
class Manager {
    constructor(managerId, managerName, department) {
        this.managerId = managerId;
        this.managerName = managerName;
        this.department = department;
    }
    displayManager() {
        console.log("Manager ID:", this.managerId);
        console.log("Manager Name:", this.managerName);
        console.log("Department:", this.department);
    }
}
exports.Manager = Manager;
