
# Lesson 11: Constructors

Constructors are special methods that run when an object is created. They initialize fields or properties and can take parameters.

## Key Concepts

- Constructors have the same name as the class
- You can define multiple constructors with different parameters

## Example

```csharp
class Animal
{
	public string Name;
	public Animal(string name)
	{
		Name = name;
	}
}

Animal a = new Animal("Dog");
Console.WriteLine(a.Name); // Dog
```

## Try It Yourself

Add a constructor to your class and use it to set initial values.