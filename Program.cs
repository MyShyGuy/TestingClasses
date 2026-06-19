namespace TestingClasses
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            PrintTitle("C# Syntax Grundlagen - Uebersicht");

            RunSection("1) Datentypen, Variablen, Operatoren", BasicsModule.Run);
            RunSection("2) Bedingungen und Schleifen", ControlFlowModule.Run);
            RunSection("3) Methoden", MethodsModule.Run);
            RunSection("4) Objektorientierung (OOP)", OopModule.Run);
            RunSection("5) Collections", CollectionsModule.Run);
            RunSection("6) Exception Handling", ExceptionModule.Run);
            RunSection("7) LINQ", LinqModule.Run);

            Console.WriteLine("\n--- 8) Asynchronitaet (async/await) ---");
            await AsyncModule.RunAsync();

            Console.WriteLine("\nAlle Module wurden ausgefuehrt.");
        }

        private static void RunSection(string title, Action action)
        {
            Console.WriteLine($"\n--- {title} ---");
            action();
        }

        private static void PrintTitle(string title)
        {
            Console.WriteLine(title);
            Console.WriteLine(new string('=', title.Length));
        }
    }
}