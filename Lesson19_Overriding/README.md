
# Lesson 19: Overriding

Overriding lets derived classes provide specific implementations for base class methods. Use the `override` keyword to change behavior.

## Key Concepts

- Use `virtual` keyword in base class methods
- Use `override` keyword in derived class methods

## Example

```csharp
class Animal
{
	public virtual void Speak() { Console.WriteLine("Animal sound"); }
}
class Cat : Animal
{
	public override void Speak() { Console.WriteLine("Meow!"); }
}

Animal a = new Cat();
a.Speak(); // Meow!
```

## Try It Yourself

Override a method in your derived class and test it.