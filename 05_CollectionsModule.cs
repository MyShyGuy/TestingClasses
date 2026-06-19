namespace TestingClasses;

internal static class CollectionsModule
{
    public static void Run()
    {
        // List<T> is a dynamic array.
        List<string> skills = ["Variables", "Loops", "Methods"];
        skills.Add("Classes");

        Console.WriteLine("List contents:");
        foreach (string skill in skills)
        {
            Console.WriteLine($"- {skill}");
        }

        // Dictionary<TKey, TValue> stores key-value pairs.
        Dictionary<string, int> pointsByTopic = new()
        {
            ["Variables"] = 10,
            ["Loops"] = 20,
            ["Methods"] = 30
        };

        Console.WriteLine("Dictionary contents:");
        foreach ((string topic, int points) in pointsByTopic)
        {
            Console.WriteLine($"- {topic}: {points}");
        }
    }
}
