
# Lesson 09: Properties

Properties provide a way to get and set values in a class, often with validation or logic.

## Key Concepts

- Auto-properties simplify code for fields
- Properties can have custom logic in getters/setters

## Example

```csharp
class Student
{
	public string Name { get; set; }
	private int _age;
	public int Age
	{
		get { return _age; }
		set { if (value > 0) _age = value; }
	}
}

Student s = new Student();
s.Name = "Eve";
s.Age = 20;
Console.WriteLine($"{s.Name}, {s.Age}");
```

## Try It Yourself

Add properties to your own class and use them.