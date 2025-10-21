using System;

namespace TransportManager.Vehicles
{
    // Класс "Автомобиль"
    public class Car : Vehicle
    {
        public Car(string name) : base(name) { }

        public override string TypeName => "Car";

        public override void DisplayInfo()
        {
            Console.WriteLine($"Автомобиль: {Name}");
        }
    }
}
