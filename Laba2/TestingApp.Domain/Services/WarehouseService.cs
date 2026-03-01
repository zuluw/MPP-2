namespace TestingApp.Domain.Services
{
    public class WarehouseService
    {
        private readonly Dictionary<int, int> _inventory = new()
        {
            { 1, 5 },  
            { 2, 10 },
            { 3, 0 }  
        };

        public void DebunkStock(int productId, int quantity)
        {
            if (!_inventory.ContainsKey(productId))
                throw new KeyNotFoundException("The product was not found in stock");

            if (_inventory[productId] < quantity)
                throw new InvalidOperationException("Not enough goods in stock");

            _inventory[productId] -= quantity;
        }

        public int GetStock(int productId) => _inventory.GetValueOrDefault(productId, 0);
    }
}