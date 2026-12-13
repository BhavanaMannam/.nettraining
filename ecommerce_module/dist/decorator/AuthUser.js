var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
function Log(target, propertyKey, descriptor) {
    console.log("Method Name:", propertyKey);
    let originalMethod = descriptor.value;
    console.log(originalMethod);
    descriptor.value = function (...a) {
        console.log("Method started");
        if (a[0] === "admin@gmail.com" && a[1] === "admin!123") {
            originalMethod.apply(this, a);
        }
        else {
            console.log("Failed to Login");
        }
        console.log("Method completed");
    };
}
export class Employee {
    login(username, password) {
        console.log("Employee logged in successfully");
    }
}
__decorate([
    Log
], Employee.prototype, "login", null);
//# sourceMappingURL=AuthUser.js.map