// Lesson 11: Constructors
using System;
class Person {
    public string Name;
    public int Age;
    public Person(string name, int age) {
        Name = name;
        Age = age;
    }
}
class Program {
    static void Main() {
        Person p = new Person("Alice", 28);
        Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
    }
}
