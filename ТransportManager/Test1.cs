using Microsoft.VisualStudio.TestTools.UnitTesting;
using TransportManager;
using TransportManager.Vehicles;

namespace TransportManager.Tests
{
    [TestClass]
    public class CarTests
    {
        [TestMethod]
        public void Car_ShouldHaveCorrectTypeAndName()
        {
            var car = new Car("Tesla Model 3");

            Assert.AreEqual("Tesla Model 3", car.Name);
            Assert.AreEqual("Car", car.TypeName);
        }
    }
}
