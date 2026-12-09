using System;

class Phone
{
    public string Model { get; set; }
    public int Battery { get; set; } // заряд от 0 до 100

    public void Charge(int amount)
    {
        Battery = Math.Min(100, Battery + amount);
    }

    public void Use(int amount)
    {
        Battery = Math.Max(0, Battery - amount);
    }
}

class Program
{
    static void Main()
    {
        var phone = new Phone { Model = "Samsung Galaxy" };

        phone.Charge(30);
        Console.WriteLine($"Заряд: {phone.Battery}%");

        phone.Use(10);
        Console.WriteLine($"Заряд: {phone.Battery}%");
    }
}

