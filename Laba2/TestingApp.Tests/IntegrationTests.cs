using TestingSystem.Core;
using TestingSystem.Core.Attributes;
using TestingApp.Domain.Services;

namespace TestingApp.Tests
{
    [TestClass]
    public class IntegrationTests
    {
        private OrderService _orderService;
        private WarehouseService _warehouse;

        [BeforeEach]
        public void Setup()
        {
            _warehouse = new WarehouseService();
            _orderService = new OrderService(_warehouse);
        }

        [TestMethod("Asynchronous сheckout: Success")]
        public async Task PlaceOrder_Success()
        {
            bool result = await _orderService.PlaceOrderAsync(1, 1);
            Assert.IsTrue(result);
            Assert.AreEqual(4, _warehouse.GetStock(1));
        }

        [TestMethod("Asynchronous checkout: Out of stock")]
        public async Task PlaceOrder_NoStock_ShouldReturnFalse()
        {
            bool result = await _orderService.PlaceOrderAsync(2, 100);
            Assert.IsFalse(result);
        }

        [AfterEach]
        public void Cleanup()
        {
            Console.Write("Cleaning up... ");
        }
    }
}