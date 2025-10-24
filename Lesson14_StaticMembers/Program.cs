// Lesson 14: Static Members
using System;
class MathHelper {
    public static int Square(int x) {
        return x * x;
    }
}
class Program {
    static void Main() {
        int result = MathHelper.Square(5);
        Console.WriteLine($"Square: {result}");
    }
}
