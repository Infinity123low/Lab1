using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using TransportManager.Managers;
using TransportManager.Vehicles;

namespace TransportManager
{
    class Program
    {
        static readonly List<string> DefaultScooters = new List<string>
        {
            "Xiaomi M365",
            "Segway Ninebot",
            "Kugoo S3",
            "Dualtron Thunder",
            "Razor E300",
            "Yamato PES 0809",
            "Inokim Light 2"
        };

        static readonly List<string> DefaultCars = new List<string>
        {
            "Tesla Model 3",
            "BMW i8",
            "Toyota Camry",
            "Audi A6",
            "Mercedes-Benz E-Class",
            "Hyundai Sonata",
            "Kia K5"
        };

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var manager = new VehicleManager();
            const string filename = "vehicles.txt";

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Меню управления транспортом ===");
                Console.WriteLine("1. Добавить электросамокат");
                Console.WriteLine("2. Добавить автомобиль");
                Console.WriteLine("3. Показать все транспортные средства");
                Console.WriteLine("4. Удалить транспорт по номеру");
                Console.WriteLine("5. Найти транспорт по названию");
                Console.WriteLine("6. Сохранить в файл");
                Console.WriteLine("7. Загрузить из файла");
                Console.WriteLine("8. Добавить демонстрационные элементы (пример)");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                var input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Ошибка ввода: введите номер пункта.");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            {
                                var name = ChooseFromList("электросамокат", DefaultScooters);
                                manager.AddVehicle(new ElectricScooter(name));
                                Console.WriteLine("Электросамокат добавлен.");
                                break;
                            }
                        case 2:
                            {
                                var name = ChooseFromList("автомобиль", DefaultCars);
                                manager.AddVehicle(new Car(name));
                                Console.WriteLine("Автомобиль добавлен.");
                                break;
                            }
                        case 3:
                            manager.DisplayAll();
                            break;
                        case 4:
                            {
                                if (!manager.Vehicles.Any())
                                {
                                    Console.WriteLine("Список пуст, удалять нечего.");
                                    break;
                                }
                                manager.DisplayAll();
                                Console.Write("Введите номер транспорта для удаления: ");
                                var idxStr = Console.ReadLine();
                                if (int.TryParse(idxStr, out int idx) && idx >= 1 && idx <= manager.Vehicles.Count)
                                {
                                    manager.RemoveVehicleAt(idx - 1);
                                    Console.WriteLine("Элемент удалён.");
                                }
                                else Console.WriteLine("Неверный номер.");
                                break;
                            }
                        case 5:
                            {
                                Console.Write("Введите часть названия для поиска: ");
                                var key = Console.ReadLine();
                                manager.FindByName(key ?? string.Empty);
                                break;
                            }
                        case 6:
                            {
                                manager.SaveToFile(filename);
                                Console.WriteLine($"Данные сохранены в '{filename}'.");
                                break;
                            }
                        case 7:
                            {
                                if (!File.Exists(filename))
                                {
                                    Console.WriteLine($"Файл '{filename}' не найден.");
                                    break;
                                }
                                manager.LoadFromFile(filename);
                                Console.WriteLine("Данные загружены из файла.");
                                break;
                            }
                        case 8:
                            {
                                manager.AddVehicle(new ElectricScooter(DefaultScooters[0]));
                                manager.AddVehicle(new ElectricScooter(DefaultScooters[1]));
                                manager.AddVehicle(new Car(DefaultCars[0]));
                                Console.WriteLine("Демонстрационные элементы добавлены.");
                                break;
                            }
                        case 0:
                            exit = true;
                            Console.WriteLine("Выход из программы.");
                            break;
                        default:
                            Console.WriteLine("Неверный пункт меню.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static string ChooseFromList(string what, IReadOnlyList<string> options)
        {
            Console.WriteLine($"\nВыберите {what} из списка:");
            for (int i = 0; i < options.Count; i++)
                Console.WriteLine($"{i + 1}. {options[i]}");
            Console.WriteLine($"{options.Count + 1}. Ввести своё название");

            while (true)
            {
                Console.Write("Ваш выбор: ");
                var s = Console.ReadLine();
                if (!int.TryParse(s, out int choice))
                {
                    Console.WriteLine("Ошибка: введите число.");
                    continue;
                }

                if (choice >= 1 && choice <= options.Count)
                    return options[choice - 1];
                else if (choice == options.Count + 1)
                {
                    Console.Write("Введите название: ");
                    var name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Название не может быть пустым.");
                        continue;
                    }
                    return name.Trim();
                }
                else
                {
                    Console.WriteLine("Неверный выбор, попробуйте ещё раз.");
                }
            }
        }
    }
}
