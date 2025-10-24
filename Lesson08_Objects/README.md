
# Lesson 08: Objects

Objects are instances of classes. They hold data and can use methods defined in their class.

## Key Concepts

- Create objects using the `new` keyword
- Access fields and methods through objects

## Example

```csharp
class Car
{
	public string Model;
	public void Drive()
	{
		Console.WriteLine($"Driving {Model}");
	}
}

Car myCar = new Car();
myCar.Model = "Tesla";
myCar.Drive();
```

## Try It Yourself

Create an object from a class and call its methods.