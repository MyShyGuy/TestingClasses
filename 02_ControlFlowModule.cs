namespace TestingClasses;

internal static class ControlFlowModule
{
    public static void Run()
    {
        int score = 74;

        // if/else handles branching based on boolean conditions.
        if (score >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (score >= 75)
        {
            Console.WriteLine("Grade: B");
        }
        else
        {
            Console.WriteLine("Grade: C");
        }

        // switch is useful when matching one value against multiple cases.
        string day = "Monday";
        switch (day)
        {
            case "Monday":
                Console.WriteLine("Start of the work week");
                break;
            case "Friday":
                Console.WriteLine("Almost weekend");
                break;
            default:
                Console.WriteLine("Regular day");
                break;
        }

        // for loop: fixed number of iterations.
        Console.Write("for loop: ");
        for (int i = 1; i <= 3; i++)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine();

        // while loop: repeats while condition remains true.
        int counter = 0;
        Console.Write("while loop: ");
        while (counter < 3)
        {
            Console.Write($"{counter} ");
            counter++;
        }
        Console.WriteLine();

        // foreach loop: iterate through each element of a collection.
        string[] topics = ["if", "switch", "loops"];
        Console.Write("foreach loop: ");
        foreach (string topic in topics)
        {
            Console.Write($"{topic} ");
        }
        Console.WriteLine();
    }
}
