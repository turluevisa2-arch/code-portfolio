using System;


class Vehicle
{
    public string Name { get; set; }

    public void TurnOn()
    {
        Console.WriteLine("Транспортное средство заведено.");
    }

    
    public virtual void TurnOff()
    {
        Console.WriteLine("Транспорт останавливается.");
    }
}


class Car : Vehicle
{
    public void Drive()
    {
        Console.WriteLine("Автомобиль едет по дороге.");
    }

    public override void TurnOff()
    {
        Console.WriteLine("Автомобиль глушит мотор.");
    }
}


class Bicycle : Vehicle
{
    public void Pedal()
    {
        Console.WriteLine("Велосипедист крутит педали.");
    }

    public override void TurnOff()
    {
        Console.WriteLine("Велосипед тормозит.");
    }
}

class Program
{
    static void Main()
    {
        Car car = new Car();
        car.Name = "Машина";
        car.TurnOn();
        car.Drive();
        car.TurnOff();

        Bicycle bicycle = new Bicycle();
        bicycle.Name = "Велосипед";
        bicycle.TurnOn();
        bicycle.Pedal();
        bicycle.TurnOff();
    }
}