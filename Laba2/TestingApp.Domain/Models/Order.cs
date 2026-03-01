namespace TestingApp.Domain.Models
{
    public class Order
    {
        public int Id { get; set; }
        public List<Product> Items { get; set; } = [];
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
    }
}
