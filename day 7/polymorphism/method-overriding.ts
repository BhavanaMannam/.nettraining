
class Animal {
    name: string;

    constructor(name: string) {
        this.name = name;
    }

    sound(): void {
        console.log(`${this.name} makes a sound`);
    }
}

class Dog extends Animal {
    sound(): void {
        console.log(`${this.name} barks`);
    }
}

class Cat extends Animal {
    sound(): void {
        console.log(`${this.name} meows`);
    }
}

const animal: Animal = new Animal("Animal");
const dog: Animal = new Dog("Dog");
const cat: Animal = new Cat("Cat");


animal.sound();
dog.sound();
cat.sound();
