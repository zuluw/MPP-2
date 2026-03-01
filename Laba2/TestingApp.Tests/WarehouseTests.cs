using TestingSystem.Core;
using TestingSystem.Core.Attributes;
using TestingApp.Domain.Services;

namespace TestingApp.Tests
{
    [TestClass]
    public class WarehouseTests
    {
        private WarehouseService _warehouse;

        [BeforeEach]
        public void Setup() => _warehouse = new WarehouseService();

        [TestMethod("Successful write-off of goods")]
        public void DebunkStock_ValidQuantity_ShouldDecreaseStock()
        {
            _warehouse.DebunkStock(1, 2);
            Assert.AreEqual(3, _warehouse.GetStock(1));
        }

        [TestMethod("Error: Write-off of more items than are in stock")]
        public void DebunkStock_TooMuch_ShouldThrow()
        {
            Assert.Throws<InvalidOperationException>(() => _warehouse.DebunkStock(1, 100));
        }

        [TestMethod("Special Fall Test: Incorrect Quantity")]
        public void FailingTest_WrongExpectation()
        {
            Assert.AreEqual(10, _warehouse.GetStock(1));
        }

        [TestMethod("Special Fall Test: Checking for null")]
        public void FailingTest_NotNullCheck()
        {
            Assert.IsNull(_warehouse);
        }

        [AfterEach]
        public void Cleanup()
        {
            Console.Write("Cleaning up... ");
        }
    }
}