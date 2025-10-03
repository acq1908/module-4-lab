using System;

interface ITransport
{
    void Move();
    void FuelUp();
}

class Car : ITransport
{
    private string Model;
    private int Speed;


public Car(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move() => Console.WriteLine($"Автомобиль {Model} движется со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Автомобиль {Model} заправлен бензином");


}

class Motorcycle : ITransport
{
    private string Model;
    private int Speed;


public Motorcycle(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move() => Console.WriteLine($"Мотоцикл {Model} движется со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Мотоцикл {Model} заправлен бензином");


}

class Plane : ITransport
{
    private string Model;
    private int Speed;


public Plane(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move() => Console.WriteLine($"Самолет {Model} летит со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Самолет {Model} заправлен авиационным топливом");


}

class Bicycle : ITransport
{
    private string Model;
    private int Speed;


public Bicycle(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Move() => Console.WriteLine($"Велосипед {Model} движется со скоростью {Speed} км/ч");
    public void FuelUp() => Console.WriteLine($"Велосипед {Model} не нуждается в топливе");


}

abstract class TransportFactory
{
    public abstract ITransport CreateTransport(string model, int speed);
}

class CarFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Car(model, speed);
}

class MotorcycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Motorcycle(model, speed);
}

class PlaneFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Plane(model, speed);
}

class BicycleFactory : TransportFactory
{
    public override ITransport CreateTransport(string model, int speed) => new Bicycle(model, speed);
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип транспорта: car, motorcycle, plane, bicycle");
        string choice = Console.ReadLine()?.ToLower();


    Console.Write("Введите модель транспорта: ");
        string model = Console.ReadLine();

        Console.Write("Введите скорость транспорта: ");
        int speed = int.Parse(Console.ReadLine() ?? "0");

        TransportFactory factory = choice switch
        {
            "car" => new CarFactory(),
            "motorcycle" => new MotorcycleFactory(),
            "plane" => new PlaneFactory(),
            "bicycle" => new BicycleFactory(),
            _ => null
        };

        if (factory == null)
        {
            Console.WriteLine("Неверный выбор транспорта");
            return;
        }

        ITransport transport = factory.CreateTransport(model, speed);
        transport.Move();
        transport.FuelUp();
    }


}
