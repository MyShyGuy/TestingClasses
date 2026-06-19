namespace TestingClasses;

internal static class MethodsModule
{
    public static void Run()
    {
        Console.WriteLine("Aufbau eines Methodenblocks:");
        Console.WriteLine("[Zugriffsmodifizierer] [static optional] [Rueckgabetyp] [Methodenname](Parameter)");
        Console.WriteLine("{");
        Console.WriteLine("    // Methodenkoerper");
        Console.WriteLine("}");

        Console.WriteLine("\nWichtige Bestandteile:");
        Console.WriteLine("- private/public/internal: Wer darf die Methode aufrufen?");
        Console.WriteLine("- static: Die Methode gehoert zur Klasse und nicht zu einem Objekt.");
        Console.WriteLine("- Rueckgabetyp: z. B. void, int, string, bool.");
        Console.WriteLine("- Methodenname: Sollte klar beschreiben, was die Methode macht.");
        Console.WriteLine("- Parameter: Eingabewerte fuer die Methode.");

        Console.WriteLine("\n1) Void-Methode:");
        PrintGreeting("C# Learner");

        Console.WriteLine("\n2) Methode mit Rueckgabewert:");
        int sum = Add(8, 12);
        Console.WriteLine($"Add result: {sum}");

        Console.WriteLine("\n3) Ueberladene Methode:");
        int extendedSum = Add(3, 4, 5);
        Console.WriteLine($"Add overload result: {extendedSum}");

        Console.WriteLine("\n4) Ausdrucksbasierte Methode:");
        int max = GetMax(11, 27);
        Console.WriteLine($"GetMax result: {max}");

        Console.WriteLine("\n5) Methode mit out-Parameter:");
        // out-Parameter geben zusaetzlich zum Rueckgabewert noch einen Wert zurueck.
        if (TryDivide(20, 4, out double result))
        {
            Console.WriteLine($"TryDivide result: {result}");
        }

        Console.WriteLine("\n6) Statische Methode vs. Instanzmethode:");
        Console.WriteLine("- Statische Methoden rufst du ueber den Klassennamen auf.");
        Console.WriteLine("- Instanzmethoden brauchen zuerst ein Objekt.");

        string staticDescription = MethodHelper.DescribeStaticMethod();
        Console.WriteLine(staticDescription);

        MethodExample example = new("Methoden-Modul");
        Console.WriteLine(example.DescribeInstanceMethod());
    }

    // void bedeutet: Die Methode fuehrt etwas aus, gibt aber keinen Wert zurueck.
    private static void PrintGreeting(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    // int als Rueckgabetyp bedeutet: Diese Methode liefert eine ganze Zahl zurueck.
    private static int Add(int x, int y)
    {
        return x + y;
    }

    // Ueberladung: Gleicher Methodenname, aber andere Parameterliste.
    private static int Add(int x, int y, int z)
    {
        return x + y + z;
    }

    // Ausdrucksbasierte Methode: Kurzform fuer einfache Rueckgaben.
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

internal static class MethodHelper
{
    public static string DescribeStaticMethod()
    {
        return "Statische Methode: Aufruf ohne Objekt, direkt ueber die Klasse.";
    }
}

internal class MethodExample
{
    public MethodExample(string moduleName)
    {
        ModuleName = moduleName;
    }

    public string ModuleName { get; }

    public string DescribeInstanceMethod()
    {
        return $"Instanzmethode: Diese Methode nutzt das Objekt mit dem Wert '{ModuleName}'.";
    }
}
