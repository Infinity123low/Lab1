using System;

namespace TransportManager.Vehicles
{
    // Класс "Электросамокат"
    public class ElectricScooter : Vehicle
    {
        public ElectricScooter(string name) : base(name) { }

        public override string TypeName => "ElectricScooter";

        public override void DisplayInfo()
        {
            Console.WriteLine($"Электросамокат: {Name}");
        }
    }
}
