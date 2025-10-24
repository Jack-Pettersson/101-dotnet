// Lesson 05: Control Flow
using System;
class Program {
    static void Main() {
        int score = 85;
        if (score >= 90) {
            Console.WriteLine("Grade: A");
        } else if (score >= 80) {
            Console.WriteLine("Grade: B");
        } else {
            Console.WriteLine("Grade: C or below");
        }
        for (int i = 0; i < 3; i++) {
            Console.WriteLine($"Loop iteration: {i}");
        }
    }
}
