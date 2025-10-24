
# Lesson 13: Access Modifiers

Access modifiers control the visibility of class members and help enforce encapsulation.

## Key Modifiers

- `public` — Accessible everywhere
- `private` — Accessible only within the same class
- `protected` — Accessible in derived classes
- `internal` — Accessible within the same assembly

## Example

```csharp
class Example
{
	public int PublicValue;
	private int PrivateValue;
	protected int ProtectedValue;
	internal int InternalValue;
}
```

## Try It Yourself

Experiment with different access modifiers in your classes.