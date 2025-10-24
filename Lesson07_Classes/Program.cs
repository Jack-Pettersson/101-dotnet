// Lesson 07: Classes
using System;

// Regular class
class Person {
    public string Name;
    public int Age;
}

// Static class
static class MathHelper {
    public static int Add(int a, int b) => a + b;
}

// Abstract class
abstract class Animal {
    public abstract void Speak();
}
class Dog : Animal {
    public override void Speak() {
        Console.WriteLine("Woof!");
    }
}

// Partial class (single file for demo)
partial class Car {
    public string Model;
}
partial class Car {
    public void Drive() {
        Console.WriteLine($"Driving {Model}");
    }
}

// Sealed class
sealed class Account {
    public double Balance { get; private set; }
    public void Deposit(double amount) {
        if (amount > 0) Balance += amount;
    }
}

class Program {
    static void Main() {
        // Regular class
        Person p = new Person();
        p.Name = "Bob";
        p.Age = 30;
        Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");

        // Static class
        int sum = MathHelper.Add(2, 3);
        Console.WriteLine($"Sum: {sum}");

        // Abstract class
        Animal a = new Dog();
        a.Speak();

        // Partial class
        Car myCar = new Car();
        myCar.Model = "Tesla";
        myCar.Drive();

        // Sealed class
        Account acc = new Account();
        acc.Deposit(100);
        Console.WriteLine($"Balance: {acc.Balance}");
    }
}
