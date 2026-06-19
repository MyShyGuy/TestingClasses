namespace TestingClasses;

internal static class LinqModule
{
    public static void Run()
    {
        List<int> numbers = [3, 8, 10, 15, 20, 21, 10, 8];
        List<string> names = ["Anna", "Bela", "Clara", "David", "Eva"];

        Console.WriteLine("LINQ results:");

        // Where: Filtert Elemente nach einer Bedingung.
        // Umsetzung: .Where(x => Bedingung)
        IEnumerable<int> evenNumbers = numbers.Where(n => n % 2 == 0);
        Console.WriteLine("\nWhere (gerade Zahlen): " + string.Join(", ", evenNumbers));

        // Select: Projiziert jedes Element in eine neue Form.
        // Umsetzung: .Select(x => neueForm)
        IEnumerable<string> evenLabels = evenNumbers.Select(n => $"Even: {n}");
        Console.WriteLine("Select (Labels): " + string.Join(" | ", evenLabels));

        // OrderBy / OrderByDescending: Sortiert aufsteigend oder absteigend.
        // Umsetzung: .OrderBy(x => Schluessel) oder .OrderByDescending(x => Schluessel)
        IEnumerable<int> orderedAsc = numbers.OrderBy(n => n);
        IEnumerable<int> orderedDesc = numbers.OrderByDescending(n => n);
        Console.WriteLine("OrderBy (asc): " + string.Join(", ", orderedAsc));
        Console.WriteLine("OrderByDescending (desc): " + string.Join(", ", orderedDesc));

        // Distinct: Entfernt Duplikate.
        // Umsetzung: .Distinct()
        IEnumerable<int> uniqueNumbers = numbers.Distinct();
        Console.WriteLine("Distinct (ohne Duplikate): " + string.Join(", ", uniqueNumbers));

        // Count: Zaehlt Elemente (optional mit Bedingung).
        // Umsetzung: .Count() oder .Count(x => Bedingung)
        int totalCount = numbers.Count();
        int evenCount = numbers.Count(n => n % 2 == 0);
        Console.WriteLine($"Count: gesamt={totalCount}, gerade={evenCount}");

        // Any: Prueft, ob mindestens ein Element eine Bedingung erfuellt.
        // Umsetzung: .Any(x => Bedingung)
        bool hasGreaterThan20 = numbers.Any(n => n > 20);
        Console.WriteLine($"Any (>20): {hasGreaterThan20}");

        // All: Prueft, ob alle Elemente eine Bedingung erfuellen.
        // Umsetzung: .All(x => Bedingung)
        bool allPositive = numbers.All(n => n > 0);
        Console.WriteLine($"All (>0): {allPositive}");

        // First / FirstOrDefault: Liefert erstes passendes Element.
        // Umsetzung: .First(x => Bedingung) oder sicherer .FirstOrDefault(x => Bedingung)
        int firstEven = numbers.First(n => n % 2 == 0);
        int maybeLarge = numbers.FirstOrDefault(n => n > 100);
        Console.WriteLine($"First (gerade): {firstEven}");
        Console.WriteLine($"FirstOrDefault (>100): {maybeLarge} (0 bedeutet: nichts gefunden)");

        // GroupBy: Gruppiert Elemente nach einem Schluessel.
        // Umsetzung: .GroupBy(x => Schluessel)
        IEnumerable<IGrouping<int, int>> groupedByRemainder = numbers.GroupBy(n => n % 2);
        Console.WriteLine("GroupBy (Rest bei Division durch 2):");
        foreach (IGrouping<int, int> group in groupedByRemainder)
        {
            string groupName = group.Key == 0 ? "Gerade" : "Ungerade";
            Console.WriteLine($"- {groupName}: {string.Join(", ", group)}");
        }

        // Take / Skip: Nimmt oder ueberspringt eine Anzahl Elemente.
        // Umsetzung: .Take(n) / .Skip(n)
        IEnumerable<string> firstTwoNames = names.Take(2);
        IEnumerable<string> skipTwoNames = names.Skip(2);
        Console.WriteLine("Take(2): " + string.Join(", ", firstTwoNames));
        Console.WriteLine("Skip(2): " + string.Join(", ", skipTwoNames));

        // ToList / ToArray: Materialisiert eine Abfrage in konkrete Collection.
        // Umsetzung: .ToList() oder .ToArray()
        List<int> evenAsList = numbers.Where(n => n % 2 == 0).ToList();
        int[] oddAsArray = numbers.Where(n => n % 2 != 0).ToArray();
        Console.WriteLine("ToList (gerade): " + string.Join(", ", evenAsList));
        Console.WriteLine("ToArray (ungerade): " + string.Join(", ", oddAsArray));
    }
}

