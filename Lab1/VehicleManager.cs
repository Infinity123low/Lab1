using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TransportManager.Vehicles;

namespace TransportManager.Managers
{
    public class VehicleManager
    {
        private readonly List<Vehicle> vehicles = new List<Vehicle>();

        public IReadOnlyList<Vehicle> Vehicles => vehicles.AsReadOnly();

        public void AddVehicle(Vehicle v)
        {
            if (v == null) throw new ArgumentNullException(nameof(v));
            vehicles.Add(v);
        }

        public bool RemoveVehicleAt(int index)
        {
            if (index < 0 || index >= vehicles.Count) return false;
            vehicles.RemoveAt(index);
            return true;
        }

        public void DisplayAll()
        {
            if (!vehicles.Any())
            {
                Console.WriteLine("Список транспортных средств пуст.");
                return;
            }

            Console.WriteLine("\n--- Список транспортных средств ---");
            for (int i = 0; i < vehicles.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                vehicles[i].DisplayInfo();
            }
        }

        public void FindByName(string substring)
        {
            if (string.IsNullOrWhiteSpace(substring))
            {
                Console.WriteLine("Пустой ключ поиска.");
                return;
            }

            var found = vehicles
                .Where(v => v.Name.IndexOf(substring, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (!found.Any())
            {
                Console.WriteLine("Совпадений не найдено.");
                return;
            }

            Console.WriteLine($"Найдено {found.Count} совпадение(ий):");
            foreach (var v in found) v.DisplayInfo();
        }

        public void SaveToFile(string path)
        {
            var lines = vehicles.Select(v => $"{v.TypeName};{Escape(v.Name)}");
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("Файл не найден", path);

            vehicles.Clear();

            var lines = File.ReadAllLines(path, Encoding.UTF8);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(new[] { ';' }, 2);
                if (parts.Length != 2) continue;
                var type = parts[0];
                var name = Unescape(parts[1]);

                if (string.Equals(type, "Car", StringComparison.OrdinalIgnoreCase))
                    vehicles.Add(new Car(name));
                else if (string.Equals(type, "ElectricScooter", StringComparison.OrdinalIgnoreCase))
                    vehicles.Add(new ElectricScooter(name));
                else
                    Console.WriteLine($"Пропущена строка: неизвестный тип '{type}'");
            }
        }

        private static string Escape(string s) => s.Replace("\n", "\\n").Replace("\r", "\\r");
        private static string Unescape(string s) => s.Replace("\\n", "\n").Replace("\\r", "\r");
    }
}
