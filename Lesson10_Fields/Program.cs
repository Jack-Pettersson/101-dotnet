// Lesson 10: Fields
using System;
class Animal {
    public string Species;
    public int Legs;
}
class Program {
    static void Main() {
        Animal a = new Animal();
        a.Species = "Dog";
        a.Legs = 4;
        Console.WriteLine($"Species: {a.Species}, Legs: {a.Legs}");
    }
}
