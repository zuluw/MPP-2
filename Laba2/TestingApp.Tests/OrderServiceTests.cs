using TestingSystem.Core;
using TestingSystem.Core.Attributes;
using TestingApp.Domain.Services;
using TestingApp.Domain.Models;

namespace TestingApp.Tests
{
    [TestClass]
    public class OrderServiceTests
    {
        private OrderService _orderService;
        private WarehouseService _warehouseService;

        [BeforeEach]
        public void Init()
        {
            _warehouseService = new WarehouseService();
            _orderService = new OrderService(_warehouseService);
        }

        [TestMethod("Calculating the order amount without a discount")]
        public void CalculateTotal_NoPromo_ShouldReturnSum()
        {
            var ids = new List<int> { 1, 2 };
            var result = _orderService.CalculateTotal(ids, "");

            Assert.AreEqual(1020m, result);
        }

        [TestMethod("Checking the application of the SAVE10 discount")]
        public void CalculateTotal_WithPromo_ShouldApplyDiscount()
        {
            var ids = new List<int> { 1 };
            var result = _orderService.CalculateTotal(ids, "SAVE10");

            Assert.AreEqual(900m, result);
        }

        [TestMethod("Exception: Product is out of stock")]
        public void CalculateTotal_OutOfStock_ShouldThrowException()
        {
            var ids = new List<int> { 3 };

            Assert.Throws<InvalidOperationException>(() =>
                _orderService.CalculateTotal(ids, ""));
        }

        [TestMethod("Exception: Product not found in the database")]
        public void CalculateTotal_NonExistentProduct_ShouldThrowException()
        {
            var ids = new List<int> { 999 };

            Assert.Throws<ArgumentException>(() =>
                _orderService.CalculateTotal(ids, ""));
        }

        [TestMethod("Asynchronous payment: Successful payment")]
        public async Task ProcessPayment_ValidAmount_ShouldReturnTrue()
        {
            bool isSuccess = await _orderService.ProcessPaymentAsync(1, 500m);

            Assert.IsTrue(isSuccess);
        }

        [TestMethod("Checking the validation of an empty order")]
        public void ValidateOrder_EmptyItems_ShouldThrowException()
        {
            var emptyOrder = new Order { Items = new List<Product>() };

            Assert.Throws<Exception>(() => _orderService.ValidateOrder(emptyOrder));
        }

        [TestCase(1, 1000)]
        [TestCase(2, 20)]
        [TestMethod("Parameterized Test: Checking Prices of Individual Products")]
        public void SingleProduct_PriceCheck(int id, int expectedPrice)
        {
            var price = _orderService.CalculateTotal(new List<int> { id }, "");
            Assert.AreEqual((decimal)expectedPrice, price);
        }

        [TestMethod("Timeout Test: Payment gateway")]
        [Timeout(500)]
        public async Task ProcessPayment_LongDelay_ShouldFailByTimeout()
        {
            await Task.Delay(2000);

            bool isSuccess = await _orderService.ProcessPaymentAsync(1, 500m);
            Assert.IsTrue(isSuccess);
        }

        [AfterEach]
        public void Cleanup()
        {
            Console.Write("Cleaning up... ");
        }
    }
}