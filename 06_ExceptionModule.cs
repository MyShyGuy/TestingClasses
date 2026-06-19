namespace TestingClasses;

internal static class ExceptionModule
{
    public static void Run()
    {
        try
        {
            // Throwing exceptions signals invalid state or input.
            ValidateAge(-1);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Caught expected exception: {ex.Message}");
        }
        finally
        {
            // finally always executes, useful for cleanup.
            Console.WriteLine("Finally block executed.");
        }
    }

    private static void ValidateAge(int age)
    {
        if (age < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative.");
        }
    }
}
