
// Parent class
class Animal {
    eat(): void {
        console.log("Animal eats food");
    }
}

// Child class 1
class Dog extends Animal {
    bark(): void {
        console.log("Dog barks");
    }
}

// Child class 2
class Cat extends Animal {
    meow(): void {
        console.log("Cat meows");
    }
}

// Object creation
const dog = new Dog();
dog.eat();
dog.bark();

const cat = new Cat();
cat.eat();
cat.meow();
