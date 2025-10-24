
# Lesson 12: Inheritance

Inheritance lets you create new classes based on existing ones. The new class (derived) inherits members from the base class.

## Key Concepts

- Use `:` to inherit from a base class
- Derived classes can add or override members

## Example

```csharp
class Animal
{
	public void Speak() { Console.WriteLine("Animal sound"); }
}
class Dog : Animal
{
	public void Bark() { Console.WriteLine("Woof!"); }
}

Dog d = new Dog();
d.Speak(); // Animal sound
d.Bark();  // Woof!
```

## Try It Yourself

Create a base class and a derived class, then use their methods.