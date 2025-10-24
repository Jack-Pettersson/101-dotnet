// Lesson 20: Overloading
using System;
class MathOps {
    public int Add(int a, int b) {
        return a + b;
    }
    public double Add(double a, double b) {
        return a + b;
    }
}
class Program {
    static void Main() {
        MathOps m = new MathOps();
        Console.WriteLine($"Int Add: {m.Add(2, 3)}");
        Console.WriteLine($"Double Add: {m.Add(2.5, 3.5)}");
    }
}
