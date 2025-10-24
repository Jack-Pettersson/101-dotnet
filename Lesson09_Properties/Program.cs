// Lesson 09: Properties
using System;
class Book {
    public string Title { get; set; }
    public int Pages { get; set; }
}
class Program {
    static void Main() {
        Book b = new Book { Title = "C# Basics", Pages = 120 };
        Console.WriteLine($"Book: {b.Title}, Pages: {b.Pages}");
    }
}
