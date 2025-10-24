// Lesson 15: Encapsulation
using System;
class Account {
    private double balance;
    public void Deposit(double amount) {
        balance += amount;
    }
    public double GetBalance() {
        return balance;
    }
}
class Program {
    static void Main() {
        Account acc = new Account();
        acc.Deposit(100);
        Console.WriteLine($"Balance: {acc.GetBalance()}");
    }
}
