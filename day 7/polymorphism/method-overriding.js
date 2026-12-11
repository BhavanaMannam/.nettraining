"use strict";
class Animal {
    name;
    constructor(name) {
        this.name = name;
    }
    sound() {
        console.log(`${this.name} makes a sound`);
    }
}
class Dog extends Animal {
    sound() {
        console.log(`${this.name} barks`);
    }
}
class Cat extends Animal {
    sound() {
        console.log(`${this.name} meows`);
    }
}
const animal = new Animal("Animal");
const dog = new Dog("Dog");
const cat = new Cat("Cat");
animal.sound();
dog.sound();
cat.sound();
