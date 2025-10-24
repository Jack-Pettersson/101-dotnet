// Lesson 04: Operators
using System;
class Program {
    static void Main() {
        int a = 10, b = 3;
        int sum = a + b;
        int product = a * b;
        int quotient = a / b;
        int remainder = a % b;
        bool isEqual = a == b;
        Console.WriteLine($"Sum: {sum}, Product: {product}, Quotient: {quotient}, Remainder: {remainder}, Equal: {isEqual}");
    }
}
