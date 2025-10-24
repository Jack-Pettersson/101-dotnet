
# Lesson 14: Static Members

Static members belong to the class itself, not to any particular object. You access them using the class name.

## Key Concepts

- Use `static` keyword for static fields and methods
- Static members are shared across all instances

## Example

```csharp
class MathHelper
{
	public static int Add(int a, int b)
	{
		return a + b;
	}
}

Console.WriteLine(MathHelper.Add(2, 3)); // 5
```

## Try It Yourself

Create a static method in your class and call it.