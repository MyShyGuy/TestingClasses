namespace TestingClasses;

internal static class OopModule
{
    public static void Run()
    {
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
