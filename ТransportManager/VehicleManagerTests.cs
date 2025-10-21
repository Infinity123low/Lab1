using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using TransportManager;
using TransportManager.Managers;
using TransportManager.Vehicles;

namespace TransportManager.Tests
{
    [TestClass]
    public class VehicleManagerTests
    {
        [TestMethod]
        public void AddVehicle_ShouldIncreaseCount()
        {
            var manager = new VehicleManager();
            var car = new Car("Toyota Camry");

            manager.AddVehicle(car);

            Assert.AreEqual(1, manager.Vehicles.Count);
            Assert.AreEqual("Toyota Camry", manager.Vehicles[0].Name);
        }

        [TestMethod]
        public void RemoveVehicleAt_ShouldRemoveCorrectly()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("Audi A6"));
            manager.AddVehicle(new ElectricScooter("Segway Ninebot"));

            bool removed = manager.RemoveVehicleAt(0);

            Assert.IsTrue(removed);
            Assert.AreEqual(1, manager.Vehicles.Count);
            Assert.AreEqual("Segway Ninebot", manager.Vehicles[0].Name);
        }

        [TestMethod]
        public void RemoveVehicleAt_InvalidIndex_ShouldReturnFalse()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("BMW i8"));

            bool result = manager.RemoveVehicleAt(5); 

            Assert.IsFalse(result);
            Assert.AreEqual(1, manager.Vehicles.Count);
        }

        [TestMethod]
        public void SaveAndLoad_ShouldRestoreData()
        {
            var manager = new VehicleManager();
            manager.AddVehicle(new Car("Tesla Model 3"));
            manager.AddVehicle(new ElectricScooter("Xiaomi M365"));

            string path = Path.GetTempFileName();
            manager.SaveToFile(path);

            var manager2 = new VehicleManager();
            manager2.LoadFromFile(path);

            Assert.AreEqual(2, manager2.Vehicles.Count);
            Assert.AreEqual("Tesla Model 3", manager2.Vehicles[0].Name);
            Assert.AreEqual("Car", manager2.Vehicles[0].TypeName);
            Assert.AreEqual("ElectricScooter", manager2.Vehicles[1].TypeName);

            File.Delete(path);
        }

        [TestMethod]
        [ExpectedException(typeof(FileNotFoundException))]
        public void LoadFromFile_ShouldThrowIfFileMissing()
        {
            var manager = new VehicleManager();
            manager.LoadFromFile("non_existing_file.txt");
        }
    }
}
