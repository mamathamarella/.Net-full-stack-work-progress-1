class Animal {
    sound(): void {
        console.log("Animal makes a sound");
    }
}

class Dog extends Animal {
    override sound(): void {
        console.log("Dog barks");
    }
}

class Cat extends Animal {
    override sound(): void {
        console.log("Cat meows");
    }
}

const animal: Animal = new Animal();
const dog: Animal = new Dog();
const cat: Animal = new Cat();

console.log("--- RUNTIME POLYMORPHISM ---");

animal.sound();
dog.sound();
cat.sound();