
// Parent class
class Grandparent {
    house(): void {
        console.log("Grandparent owns a house");
    }
}

// Child class
class Parent extends Grandparent {
    car(): void {
        console.log("Parent owns a car");
    }
}

// Grandchild class
class Child extends Parent {
    bike(): void {
        console.log("Child owns a bike");
    }
}

// Object creation
const obj = new Child();

obj.house();
obj.car();
obj.bike();
