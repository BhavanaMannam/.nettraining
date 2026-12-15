export class User {
    userId;
    name;
    email;
    accountStatus = "Active";
    loginAttempts = 0;
    constructor(userId, name, email) {
        this.userId = userId;
        this.name = name;
        this.email = email;
    }
    login() {
        this.loginAttempts++;
        console.log(`${this.name} logged in successfully.`);
    }
}
