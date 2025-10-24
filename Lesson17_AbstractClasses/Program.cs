// Lesson 17: Abstract Classes
using System;
abstract class Shape {
    public abstract double Area();
}
class Circle : Shape {
    public double Radius;
    public override double Area() {
        return Math.PI * Radius * Radius;
    }
}
class Program {
    static void Main() {
        Circle c = new Circle { Radius = 2.0 };
        Console.WriteLine($"Circle area: {c.Area()}");
    }
}
