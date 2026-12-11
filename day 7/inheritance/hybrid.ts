
// Parent class
class Person {
    displayPerson(): void {
        console.log("This is a person");
    }
}

// Hierarchical inheritance
class Student extends Person {
    study(): void {
        console.log("Student is studying");
    }
}

class Teacher extends Person {
    teach(): void {
        console.log("Teacher is teaching");
    }
}

// Interface
interface Sports {
    play(): void;
}

// Hybrid inheritance using multilevel + interface
class CollegeStudent extends Student implements Sports {
    play(): void {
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
