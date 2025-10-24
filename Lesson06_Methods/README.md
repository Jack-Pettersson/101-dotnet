
# Lesson 06: Methods

Methods are blocks of code that perform specific tasks and help organize your program.

## Key Concepts

- Methods are defined inside classes
- Methods can take parameters and return values

## Example

```csharp
class Calculator
{
	public int Add(int a, int b)
	{
		return a + b;
	}
}

Calculator calc = new Calculator();
Console.WriteLine(calc.Add(2, 3)); // 5
```

## Try It Yourself

Create your own method and call it from `Main()`.