// Lesson 16: Interfaces
using System;
interface IAnimal {
    void Speak();
}
class Cat : IAnimal {
    public void Speak() {
        Console.WriteLine("Meow!");
    }
}
class Program {
    static void Main() {
        IAnimal animal = new Cat();
        animal.Speak();
    }
}
