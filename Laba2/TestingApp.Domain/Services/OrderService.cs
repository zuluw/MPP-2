using TestingApp.Domain.Models;

namespace TestingApp.Domain.Services
{
    public class OrderService(WarehouseService warehouse)
    {
        private readonly WarehouseService _warehouse = warehouse;

        private readonly List<Product> _dbProducts = new()
        {
            new Product(1, "Laptop", 1000m, 5),
            new Product(2, "Mouse", 20m, 10),
            new Product(3, "Keyboard", 50m, 0)
        };

        public async Task<bool> PlaceOrderAsync(int productId, int quantity)
        {
            await Task.Delay(20);

            try
            {
                _warehouse.DebunkStock(productId, quantity);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public decimal CalculateTotal(List<int> productIds, string promoCode)
        {
            decimal total = 0;
            foreach (var id in productIds)
            {
                var product = _dbProducts.FirstOrDefault(p => p.Id == id);
                
                if (product == null)
                {
                    throw new ArgumentException($"Product {id} not found");
                }

                if (product.StockQuantity <= 0) 
                {
                    throw new InvalidOperationException($"Product {product.Name} is out of stock");
                }

                total += product.Price;
            }

            if (promoCode == "SAVE10")
            {
                total *= 0.9m;
            }

            return total;
        }

        public async Task<bool> ProcessPaymentAsync(int orderId, decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            await Task.Delay(100);
            return true;
        }

        public void ValidateOrder(Order order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            if (!order.Items.Any())
            {
                throw new Exception("Order is empty");
            }
        }
    }
}