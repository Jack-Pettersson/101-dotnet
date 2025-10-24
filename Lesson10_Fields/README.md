
# Lesson 10: Fields

Fields are variables declared inside classes. They store data for each object and can be accessed by methods and properties.

## Key Concepts

- Fields are usually private and accessed via properties
- Fields store object state

## Example

```csharp
class Book
{
	private string title;
	public void SetTitle(string t)
	{
		title = t;
	}
	public void PrintTitle()
	{
		Console.WriteLine(title);
	}
}

Book b = new Book();
b.SetTitle("C# Basics");
b.PrintTitle();
```

## Try It Yourself

Add fields to your class and use them in methods.