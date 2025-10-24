
# Lesson 20: Overloading

Overloading allows multiple methods with the same name but different parameters. It helps make code more flexible and readable.

## Key Concepts

- Methods can be overloaded by changing parameter types or count
- Overloading does not depend on return type

## Example

```csharp
class Printer
{
	public void Print(string message)
	{
		Console.WriteLine(message);
	}
	public void Print(int number)
	{
		Console.WriteLine(number);
	}
}

Printer p = new Printer();
p.Print("Hello");
p.Print(123);
```

## Try It Yourself

Create overloaded methods in your class and call them.