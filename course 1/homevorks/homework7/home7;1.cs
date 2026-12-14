abstract class Character
{
    public string Name { get; set; }

    public abstract void Attack();
}

class Warrior : Character
{
    public override void Attack()
    {
        Console.WriteLine("Воин атакует мечом!");
    }
}

class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine("Маг выпускает огненный шар!");
    }
}

class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine("Лучник стреляет из лука!");
    }
}

class Program
{
    static void Main()
    {
        Character[] team =
        {
            new Warrior { Name = "Алекс" },
            new Mage { Name = "Лия" },
            new Archer { Name = "Робин" }
        };

        foreach (var c in team)
        {
            Console.Write($"{c.Name}: ");
            c.Attack();
        }
    }
}
