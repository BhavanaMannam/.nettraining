"use strict";
// Child implements both interfaces
class Child {
    fatherProperty() {
        console.log("Father's property inherited");
    }
    motherProperty() {
        console.log("Mother's property inherited");
    }
    childProperty() {
        console.log("Child's own property");
    }
}
// Object creation
const obj = new Child();
obj.fatherProperty();
obj.motherProperty();
obj.childProperty();
