/*
function course (target: Function) {

console.log("Course Decorator executed...");

console.log("Class Name:", target);

}
@course

export class Subject{

constructor() {

console.log("Subject Object created ");

}

}*/
function university(target: Function) {

    console.log("University Decorator executed...");

    console.log("Class Name:", target.name);

}

@university
export class College {

    constructor() {
        console.log("university");
    }

}