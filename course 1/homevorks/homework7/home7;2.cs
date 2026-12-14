class Transport
{
    public string Model { get; set; }
    protected int Speed = 0;

    public void ShowInfo()
    {
        Console.WriteLine($"Модель: {Model}, скорость: {Speed} км/ч");
    }

    public virtual void Move()
    {
        Console.WriteLine("Транспорт движется");
    }
}

class Car : Transport
{
    public void Accelerate(int value)
    {
        if (Speed + value > 200)
        {
            Console.WriteLine("Слишком большая скорость!");
            return;
        }
        Speed += value;
    }

    public override void Move()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}

class Bicycle : Transport
{
    public void Pedal()
    {
        Speed += 5;
    }

    public override void Move()
    {
        Console.WriteLine("Велосипед крутит педали");
    }
}

class Program
{
    static void Main()
    {
        var car = new Car { Model = "Audi" };
        car.Accelerate(100);
        car.ShowInfo();
        car.Move();

        var bike = new Bicycle { Model = "Cube" };
        bike.Pedal();
        bike.ShowInfo();
        bike.Move();
    }
}
