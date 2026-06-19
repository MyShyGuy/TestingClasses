namespace TestingClasses;

internal static class MethodsModule
{
    public static void Run()
    {
        PrintGreeting("C# Learner");

        int sum = Add(8, 12);
        Console.WriteLine($"Add result: {sum}");

        int max = GetMax(11, 27);
        Console.WriteLine($"GetMax result: {max}");

        // out parameters can return additional values.
        if (TryDivide(20, 4, out double result))
        {
            Console.WriteLine($"TryDivide result: {result}");
        }
    }

    private static void PrintGreeting(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    private static int Add(int x, int y)
    {
        return x + y;
    }

    private static int GetMax(int x, int y) => x > y ? x : y;

    private static bool TryDivide(int x, int y, out double result)
    {
        if (y == 0)
        {
            result = 0;
            return false;
        }

        result = (double)x / y;
        return true;
    }
}
