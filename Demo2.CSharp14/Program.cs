using System.Collections.Generic;

var dog = new Animal()
{
    Name = "  Buddy  ",
    Numbers = [1, 2, 3],
};

// Field-backed properties
Console.WriteLine($"Field-backed properties: '{dog.Name}'");

// Extension properties and methods
Console.WriteLine($"Extension properties and methods: {dog.Numbers.Summer}");

// First-class Span<T> conversions
Console.WriteLine($"First-class Span<T> conversions: {Calc(dog.Numbers.ToArray())}");

// Null-conditional assignment
dog = SetSpecialNumbers(dog);
Console.WriteLine($"Null-conditional assignment: {string.Join(", ", dog?.Numbers ?? [])}");

// Parameter modifiers in lambdas
var x = 10;
Increment(ref x);
Console.WriteLine($"Parameter modifiers in lambdas: {x}");

// Collection expression extensions
int[] baseNumbers = [1, 2, 3];
int[] extended = [.. baseNumbers, 10];
Console.WriteLine($"Collection expression extensions: {string.Join(", ", extended)}");

public class Animal
{
    // Automatic backing field with custom logic
    public string Name
    {
        get => field;
        set => field = value?.Trim() ?? string.Empty;
    }

    public List<int> Numbers { get; set; } = new();
}

public static class ListExtensions
{
    extension(List<int> @this)
    {
        public int Summer => @this.Aggregate(0, (a, b) => a + b);
    }
}

public partial class Program
{
    static int Calc(Span<int> numbers)
    {
        var sum = 0;

        foreach (var number in numbers)
        {
            sum += number * 2;
        }

        return sum;
    }

    static Animal? SetSpecialNumbers(Animal? animal)
    {
        animal?.Numbers = [42, 7, 13];

        return animal;
    }

    static void Increment(ref int x)
    {
        x++;
    }
}