// Lesson 06: Methods
using System;
class Program {
    static void Hello() {
        Console.WriteLine("Hello from a method!");
    }
    static int Add(int a, int b) {
        return a + b;
    }
    
    static void Main() {
        Hello();
        int result = Add(5, 3);
        Console.WriteLine($"Sum: {result}");
    }
}