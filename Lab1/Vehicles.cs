using System;

namespace TransportManager.Vehicles
{
    // Базовый класс "Транспортное средство"
    public abstract class Vehicle
    {
        public string Name { get; protected set; }

        public virtual string TypeName => "Vehicle";

        protected Vehicle(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{TypeName}: {Name}");
        }
    }
}
