export class Manager {

    managerId: number;
    managerName: string;
    department: string;

    constructor(
        managerId: number,
        managerName: string,
        department: string
    ) {
        this.managerId = managerId;
        this.managerName = managerName;
        this.department = department;
    }

    displayManager(): void {
        console.log("Manager ID:", this.managerId);
        console.log("Manager Name:", this.managerName);
        console.log("Department:", this.department);
    }
}