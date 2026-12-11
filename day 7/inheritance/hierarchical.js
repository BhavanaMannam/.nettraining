"use strict";
// Parent class
class Animal {
    eat() {
        console.log("Animal eats food");
    }
}
// Child class 1
class Dog extends Animal {
    bark() {
        console.log("Dog barks");
    }
}
// Child class 2
class Cat extends Animal {
    meow() {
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
