// Lesson 08: Objects
using System;
class Car {
    public string Model;
    public int Year;
}
class Program {
    static void Main() {
        Car myCar = new Car();
        myCar.Model = "Toyota";
        myCar.Year = 2020;
        Console.WriteLine($"Car: {myCar.Model}, Year: {myCar.Year}");
    }
}
