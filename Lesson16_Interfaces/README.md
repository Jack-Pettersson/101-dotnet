
# Lesson 16: Interfaces

Interfaces define contracts for classes. A class that implements an interface must provide the interface's methods.

## Key Concepts

- Use `interface` keyword to define an interface
- Implement interface methods in your class

## Example

```csharp
interface IAnimal
{
	void Speak();
}

class Dog : IAnimal
{
	public void Speak() { Console.WriteLine("Woof!"); }
}

IAnimal animal = new Dog();
animal.Speak(); // Woof!
```

## Try It Yourself

Define an interface and implement it in a class.