import { UserType } from "../types/UserType.js";

export class User{
    private userDetails: UserType;
    constructor(userDetails: UserType){
        this.userDetails = userDetails;
    }
    public getUserDetails(): UserType{
        return this.userDetails;
    }
    public getUser(): UserType{
        return this.userDetails;
    }
}
export function callUsers(details: UserType){
    let u1=new User(details);
    return u1.getUserDetails();

}
