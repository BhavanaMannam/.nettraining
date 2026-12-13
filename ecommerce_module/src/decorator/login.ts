function validate(target: any, propertyKey: string) {

    console.log("Validator decorator Executed...");

    const values = new WeakMap<object, any>();

    Object.defineProperty(target, propertyKey, {
        configurable: true,
        enumerable: true,

        get: function () {
            return values.get(this);
        },

        set: function (newValue: any) {

            if (propertyKey === "username") {

                if (newValue.trim() === "") {
                    throw new Error("Username cannot be empty");
                }

            }

            else if (propertyKey === "password") {

                if (newValue.trim() === "") {
                    throw new Error("Password cannot be empty");
                }

            }

            values.set(this, newValue);
        }
    });
}

export class User {

    @validate
    username: string = "reddy#12";

    @validate
    password: string = "admin@123";

    login() {
        console.log("Login Successful");
    }
}