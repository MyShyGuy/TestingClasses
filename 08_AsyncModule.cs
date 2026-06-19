namespace TestingClasses;

internal static class AsyncModule
{
    public static async Task RunAsync()
    {
        // async/await allows non-blocking waiting for asynchronous operations.
        string message = await SimulateWorkAsync();
        Console.WriteLine(message);
    }

    private static async Task<string> SimulateWorkAsync()
    {
        await Task.Delay(300);
        return "Async work finished.";
    }
}
