
# Lesson 18: Polymorphism

Polymorphism lets you use derived class objects through base class references. It enables flexible and reusable code.

## Key Concepts

- Use base class references to hold derived class objects
- Override methods to provide specific behavior

## Example

```csharp
class Animal
{
	public virtual void Speak() { Console.WriteLine("Animal sound"); }
}
class Dog : Animal
{
	public override void Speak() { Console.WriteLine("Woof!"); }
}

Animal a = new Dog();
a.Speak(); // Woof!
```

## Try It Yourself

Override a method in a derived class and use polymorphism.