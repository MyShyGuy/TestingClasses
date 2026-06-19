namespace TestingClasses;

internal static class BasicsModule
{
    public static void Run()
    {
        // Primitive and common value types.
        int age = 28;
        double height = 1.82;
        bool isLearning = true;
        char grade = 'A';

        // String interpolation is a readable way to compose output text.
        string learner = "Matthias";
        Console.WriteLine($"Name: {learner}, Age: {age}, Height: {height}, Learning: {isLearning}, Grade: {grade}");

        // Constants are immutable after initialization.
        const double Pi = 3.14159;
        Console.WriteLine($"Const example (Pi): {Pi}");

        // Type inference with var keeps code concise while preserving static typing.
        var points = 120;
        Console.WriteLine($"Inferred type value: {points}");

        // Basic operators.
        int a = 10;
        int b = 3;
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"a % b = {a % b}");
    }
}
