
# Lesson 15: Encapsulation

Encapsulation hides internal details and exposes only what is necessary. It helps protect data and organize code.

## Key Concepts

- Use private fields and public properties/methods
- Encapsulation improves maintainability and security

## Example

```csharp
class Account
{
	private double balance;
	public void Deposit(double amount)
	{
		if (amount > 0) balance += amount;
	}
	public double GetBalance()
	{
		return balance;
	}
}

Account acc = new Account();
acc.Deposit(100);
Console.WriteLine(acc.GetBalance()); // 100
```

## Try It Yourself

Encapsulate fields in your class and provide public methods to access them.