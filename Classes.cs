namespace TestingClasses
{
    internal class Character
    {
        public Character(string name, int health, int strength)
        {
            Name = name;
            Health = health;
            Strength = strength;
        }

        public string Name { get; }
        public int Health { get; }
        public int Strength { get; }

        public virtual void Attack()
        {
            Console.WriteLine($"{Name} attacks with strength {Strength}!");
        }

        public virtual string Describe()
        {
            return $"{Name} (HP: {Health}, STR: {Strength})";
        }
    }

    internal class Mage : Character
    {
        // : base(...) ruft den Konstruktor der Basisklasse auf,
        // damit geerbte Eigenschaften dort korrekt initialisiert werden.
        public Mage(string name, int health, int strength, int mana)
            : base(name, health, strength)
        {
            Mana = mana;
        }

        public int Mana { get; }

        public override void Attack()
        {
            Console.WriteLine($"{Name} casts a spell with mana {Mana}!");
        }

        public override string Describe()
        {
            return $"{base.Describe()}, MANA: {Mana}";
        }
    }
}