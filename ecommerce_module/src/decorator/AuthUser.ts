
function Log(
    target: any,
    propertyKey: string,
    descriptor: PropertyDescriptor
) {
    console.log("Method Name:", propertyKey);

    let originalMethod = descriptor.value;

    console.log(originalMethod);

    descriptor.value = function (...a: any[]) {

        console.log("Method started");

        if (a[0] === "admin@gmail.com" && a[1] === "admin!123") {

            originalMethod.apply(this, a);

        } else {

            console.log("Failed to Login");

        }

        console.log("Method completed");
    };
}

export class Employee {

    @Log
    login(username: string, password: string) {
        console.log("Employee logged in successfully");
    }

}
