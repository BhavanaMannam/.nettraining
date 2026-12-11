"use strict";
// Parent class
class Person {
    displayPerson() {
        console.log("This is a person");
    }
}
// Hierarchical inheritance
class Student extends Person {
    study() {
        console.log("Student is studying");
    }
}
class Teacher extends Person {
    teach() {
        console.log("Teacher is teaching");
    }
}
// Hybrid inheritance using multilevel + interface
class CollegeStudent extends Student {
    play() {
        console.log("College student is playing sports");
    }
}
// Object creation
const student = new CollegeStudent();
student.displayPerson();
student.study();
student.play();
const teacher = new Teacher();
teacher.displayPerson();
teacher.teach();
