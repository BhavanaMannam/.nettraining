export class User {
    constructor(userDetails) {
        this.userDetails = userDetails;
    }
    getUserDetails() {
        return this.userDetails;
    }
    getUser() {
        return this.userDetails;
    }
}
export function callUsers(details) {
    let u1 = new User(details);
    return u1.getUserDetails();
}
//# sourceMappingURL=users.js.map