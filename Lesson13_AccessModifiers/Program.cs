// Lesson 13: Access Modifiers
using System;
class Sample {
    public int PublicValue = 1;
    private int PrivateValue = 2;
    protected int ProtectedValue = 3;
    internal int InternalValue = 4;
    public void ShowValues() {
        Console.WriteLine($"Public: {PublicValue}, Private: {PrivateValue}, Protected: {ProtectedValue}, Internal: {InternalValue}");
    }
}
class Program {
    static void Main() {
        Sample s = new Sample();
        s.ShowValues();
        Console.WriteLine($"Accessing public: {s.PublicValue}");
        // Private, protected, and internal values are not accessible here
    }
}
