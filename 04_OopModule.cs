namespace TestingClasses;

internal static class OopModule
{
    public static void Run()
    {
        Console.WriteLine("Vererbung mit : base(...):");
        Console.WriteLine("- : base(name, health, strength) ruft zuerst den Konstruktor der Basisklasse Character auf.");
        Console.WriteLine("- So werden geerbte Werte wie Name, Health und Strength in Character gesetzt.");
        Console.WriteLine("- Danach setzt der Konstruktor der abgeleiteten Klasse Mage die eigene Eigenschaft Mana.\n");

        // Object creation with constructor arguments.
        Character warrior = new("Aragorn", 100, 20);
        Mage mage = new("Gandalf", 80, 25, 50);

        Console.WriteLine(warrior.Describe());
        Console.WriteLine(mage.Describe());

        // Polymorphism: base reference can hold a derived instance.
        Character polymorphicReference = mage;
        polymorphicReference.Attack();
    }
}
