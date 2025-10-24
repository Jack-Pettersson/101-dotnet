// Lesson 12: Inheritance
using System;
class Animal {
    public string Name;
}
class Dog : Animal {
    public void Bark() {
        Console.WriteLine("Woof!");
    }
}
class Program {
    static void Main() {
        Dog d = new Dog();
        d.Name = "Rex";
        Console.WriteLine($"Dog's name: {d.Name}");
        d.Bark();
    }
}
