
# Lesson 17: Abstract Classes

Abstract classes cannot be instantiated and may contain abstract methods. Derived classes must implement abstract methods.

## Key Concepts

- Use `abstract` keyword for abstract classes and methods
- Abstract methods have no body in the base class

## Example

```csharp
abstract class Shape
{
	public abstract double Area();
}

class Circle : Shape
{
	public double Radius;
	public override double Area() => Math.PI * Radius * Radius;
}

Circle c = new Circle { Radius = 2 };
Console.WriteLine(c.Area());
```

## Try It Yourself

Create an abstract class and a derived class that implements its methods.