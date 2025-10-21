using Microsoft.VisualStudio.TestTools.UnitTesting;
using TransportManager;
using TransportManager.Vehicles;

namespace TransportManager.Tests
{
    [TestClass]
    public class ElectricScooterTests
    {
        [TestMethod]
        public void ElectricScooter_ShouldHaveCorrectTypeAndName()
        {
            var scooter = new ElectricScooter("Xiaomi M365");
            Assert.AreEqual("Xiaomi M365", scooter.Name);
            Assert.AreEqual("ElectricScooter", scooter.TypeName);
        }
    }
}
