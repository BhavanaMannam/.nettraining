
// First interface
interface Father {
    fatherProperty(): void;
}

// Second interface
interface Mother {
    motherProperty(): void;
}

// Child implements both interfaces
class Child implements Father, Mother {

    fatherProperty(): void {
        console.log("Father's property inherited");
    }

    motherProperty(): void {
        console.log("Mother's property inherited");
    }

    childProperty(): void {
        console.log("Child's own property");
    }
}

// Object creation
const obj = new Child();

obj.fatherProperty();
obj.motherProperty();
obj.childProperty();
